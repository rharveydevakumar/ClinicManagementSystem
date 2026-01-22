# AWS Deployment Architecture - Clinic Management System

## Overview
Production-ready SaaS architecture for multi-tenant clinic management system.
**Region**: `ap-south-1` (Mumbai, India) - Low latency for Indian users

---

## Architecture Diagram (High-Level)

```
┌─────────────────────────────────────────────────────────────────┐
│                         AWS Cloud                                │
│                                                                   │
│  ┌────────────────────────────────────────────────────────────┐ │
│  │                     Route 53 (DNS)                         │ │
│  │           api.clinicms.com / app.clinicms.com              │ │
│  └────────────────────┬───────────────────────────────────────┘ │
│                       │                                           │
│  ┌────────────────────▼───────────────────────────────────────┐ │
│  │                CloudFront (CDN)                            │ │
│  │              SSL/TLS Termination                           │ │
│  └────────────────────┬───────────────────────────────────────┘ │
│                       │                                           │
│  ┌────────────────────▼───────────────────────────────────────┐ │
│  │          Application Load Balancer (ALB)                   │ │
│  │             Health Checks, SSL, WAF                        │ │
│  └────────────────┬───────────────────────────────────────────┘ │
│                   │                                               │
│  ┌────────────────▼───────────────────────────────────────────┐ │
│  │              ECS Fargate Cluster                           │ │
│  │                                                            │ │
│  │  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐   │ │
│  │  │ API Service  │  │ API Service  │  │ API Service  │   │ │
│  │  │  (Task 1)    │  │  (Task 2)    │  │  (Task 3)    │   │ │
│  │  │ .NET 8 API   │  │ .NET 8 API   │  │ .NET 8 API   │   │ │
│  │  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘   │ │
│  │         │                  │                  │           │ │
│  │         └──────────────────┼──────────────────┘           │ │
│  │                            │                              │ │
│  └────────────────────────────┼──────────────────────────────┘ │
│                               │                                 │
│  ┌────────────────────────────▼──────────────────────────────┐ │
│  │            Amazon RDS PostgreSQL (Multi-AZ)               │ │
│  │                 Primary + Standby                         │ │
│  └────────────────────────────┬──────────────────────────────┘ │
│                               │                                 │
│  ┌────────────────────────────▼──────────────────────────────┐ │
│  │          ElastiCache (Redis) - Session & Cache            │ │
│  └───────────────────────────────────────────────────────────┘ │
│                                                                  │
│  ┌───────────────────────────────────────────────────────────┐ │
│  │           Amazon S3 - File Storage                        │ │
│  │     (Prescriptions, Reports, Profile Pictures)            │ │
│  └───────────────────────────────────────────────────────────┘ │
│                                                                  │
│  ┌───────────────────────────────────────────────────────────┐ │
│  │       CloudWatch - Logs, Metrics, Alarms                  │ │
│  └───────────────────────────────────────────────────────────┘ │
│                                                                  │
└──────────────────────────────────────────────────────────────────┘
```

---

## 1. Compute Layer (ECS Fargate)

### 1.1 Why ECS Fargate over EC2/Lambda?
| Factor | ECS Fargate | EC2 | Lambda |
|--------|-------------|-----|--------|
| Cost | Pay-per-use, no idle costs | Fixed monthly cost | Cheapest for low traffic |
| Scaling | Auto-scaling, fast | Manual/ASG, slower | Instant, cold start issue |
| Maintenance | AWS managed | OS patching required | Fully managed |
| Long requests | ✅ Supports | ✅ Supports | ❌ 15-min timeout |
| WebSockets | ✅ Supports | ✅ Supports | ❌ Not ideal |
| **Recommendation** | ✅ **BEST for SaaS** | For very high traffic | For event-driven tasks |

### 1.2 ECS Service Configuration

**Service Name**: `clinicms-api-service`

**Task Definition**:
```yaml
Family: clinicms-api
CPU: 1024 (1 vCPU)
Memory: 2048 MB (2 GB)
NetworkMode: awsvpc

ContainerDefinitions:
  - Name: api-container
    Image: <AWS_ACCOUNT_ID>.dkr.ecr.ap-south-1.amazonaws.com/clinicms-api:latest
    PortMappings:
      - ContainerPort: 8080
        Protocol: tcp
    Environment:
      - Name: ASPNETCORE_ENVIRONMENT
        Value: Production
      - Name: DATABASE_HOST
        Value: <RDS_ENDPOINT>
      - Name: REDIS_HOST
        Value: <ELASTICACHE_ENDPOINT>
    Secrets: # Stored in AWS Secrets Manager
      - Name: DATABASE_PASSWORD
        ValueFrom: arn:aws:secretsmanager:...
      - Name: JWT_SECRET
        ValueFrom: arn:aws:secretsmanager:...
    LogConfiguration:
      LogDriver: awslogs
      Options:
        awslogs-group: /ecs/clinicms-api
        awslogs-region: ap-south-1
        awslogs-stream-prefix: api
```

**Auto Scaling**:
```yaml
MinTasks: 2
MaxTasks: 10
DesiredCount: 2

Scaling Policies:
  - Type: TargetTrackingScaling
    MetricType: ECSServiceAverageCPUUtilization
    TargetValue: 70

  - Type: TargetTrackingScaling
    MetricType: ALBRequestCountPerTarget
    TargetValue: 1000
```

---

## 2. Database Layer (Amazon RDS)

### 2.1 RDS PostgreSQL Configuration

**Instance Class**: `db.t3.medium` (2 vCPUs, 4 GB RAM)
- Start small, scale to `db.r6g.xlarge` as needed

**Storage**:
- Type: General Purpose SSD (gp3)
- Size: 100 GB (with auto-scaling to 500 GB)
- IOPS: 3000
- Throughput: 125 MB/s

**Multi-AZ Deployment**: ✅ **Enabled**
- Automatic failover to standby in case of failure
- ~1-2 minutes downtime during failover

**Backup**:
- Automated backups: 7-day retention
- Backup window: 02:00 AM - 03:00 AM IST
- Point-in-time recovery enabled

**Security**:
- Encryption at rest: ✅ Enabled (AWS KMS)
- Encryption in transit: ✅ SSL/TLS enforced
- Security Group: Allow inbound only from ECS tasks

**Connection Pooling**:
- Use Npgsql connection pooling in .NET
- Min Pool Size: 5
- Max Pool Size: 100

---

### 2.2 Database Maintenance

**Minor Version Upgrades**: Auto-upgrade during maintenance window
**Maintenance Window**: Sunday 01:00 AM - 02:00 AM IST
**Performance Insights**: Enabled (for query optimization)

---

## 3. Caching Layer (ElastiCache Redis)

### 3.1 Use Cases
1. **Session Storage** (JWT refresh tokens)
2. **API Response Caching** (Doctor schedules, drug master)
3. **Rate Limiting** (API throttling)
4. **Temporary Data** (OTP storage for future SMS integration)

### 3.2 Configuration

**Node Type**: `cache.t3.micro` (0.5 GB RAM)
- Scale to `cache.r6g.large` (13 GB RAM) for production

**Cluster Mode**: Disabled (for simplicity)
**Replication**: 1 Primary + 1 Replica
**Automatic Failover**: Enabled

**Security**:
- In-transit encryption: ✅ Enabled
- At-rest encryption: ✅ Enabled
- AUTH token: Enabled

**Eviction Policy**: `volatile-lru` (Least Recently Used)

---

## 4. File Storage (Amazon S3)

### 4.1 Bucket Structure

```
clinicms-production/
├── prescriptions/
│   ├── {tenantId}/
│   │   └── {prescriptionId}.pdf
├── attachments/
│   ├── {tenantId}/
│   │   └── {consultationId}/
│   │       ├── report-1.pdf
│   │       └── scan-1.jpg
├── profile-pictures/
│   ├── {tenantId}/
│   │   └── {userId}.jpg
└── invoices/
    ├── {tenantId}/
        └── {invoiceId}.pdf
```

### 4.2 S3 Configuration

**Bucket Name**: `clinicms-production`
**Region**: `ap-south-1`

**Lifecycle Policies**:
- Prescriptions: Retain indefinitely
- Attachments: Transition to Glacier after 1 year
- Invoices: Retain for 7 years (legal compliance)

**Security**:
- Block public access: ✅ Enabled
- Server-side encryption: AES-256
- Versioning: Enabled (for prescriptions & invoices)
- Access: Pre-signed URLs (30-min expiry)

**CORS Configuration** (for direct uploads from frontend):
```json
[
  {
    "AllowedHeaders": ["*"],
    "AllowedMethods": ["PUT", "POST", "GET"],
    "AllowedOrigins": ["https://app.clinicms.com"],
    "ExposeHeaders": ["ETag"]
  }
]
```

---

## 5. Load Balancer (Application Load Balancer)

### 5.1 ALB Configuration

**Name**: `clinicms-api-alb`
**Scheme**: Internet-facing
**IP Address Type**: IPv4

**Listeners**:
1. **HTTP (Port 80)**: Redirect to HTTPS
2. **HTTPS (Port 443)**: Forward to ECS target group

**SSL Certificate**: AWS Certificate Manager (ACM)
- Domain: `*.clinicms.com`
- Auto-renewal enabled

**Target Group**:
```yaml
Name: clinicms-ecs-targets
Protocol: HTTP
Port: 8080
TargetType: IP (for Fargate)

HealthCheck:
  Path: /health
  Interval: 30s
  Timeout: 5s
  HealthyThreshold: 2
  UnhealthyThreshold: 3
```

**Stickiness**: Enabled (for session consistency)
- Type: Application-based (ALB cookie)
- Duration: 1 hour

---

## 6. Content Delivery (CloudFront)

### 6.1 Use Cases
- Cache static assets (if serving frontend from S3)
- Reduce latency for global users (if expanding beyond India)
- DDoS protection

### 6.2 Configuration (Optional for Phase 1)

**Origin**: ALB (`clinicms-api-alb`)
**Caching**: Cache API responses with short TTL (5 minutes)
**WAF Integration**: AWS WAF for security rules

---

## 7. Secrets Management (AWS Secrets Manager)

### 7.1 Secrets Stored

```json
{
  "database": {
    "host": "clinicms-db.xxxx.ap-south-1.rds.amazonaws.com",
    "port": 5432,
    "database": "clinicms",
    "username": "dbadmin",
    "password": "<auto-generated>"
  },
  "jwt": {
    "secret": "<256-bit-key>",
    "issuer": "https://api.clinicms.com",
    "audience": "clinicms-app",
    "expirationMinutes": 60
  },
  "redis": {
    "host": "clinicms-cache.xxxx.cache.amazonaws.com",
    "port": 6379,
    "authToken": "<auto-generated>"
  },
  "aws": {
    "s3BucketName": "clinicms-production",
    "region": "ap-south-1"
  }
}
```

### 7.2 Rotation Policy
- Database password: Every 90 days
- JWT secret: Every 180 days
- Redis AUTH token: Every 90 days

---

## 8. Monitoring & Logging (CloudWatch)

### 8.1 Log Groups

```
/ecs/clinicms-api          # Application logs
/rds/postgresql/error      # Database error logs
/alb/access-logs           # ALB access logs
```

**Retention**: 30 days (cost-effective)

### 8.2 Metrics & Alarms

**Key Metrics**:
1. ECS CPU/Memory utilization
2. RDS CPU, connections, storage
3. ALB request count, latency, error rate
4. Redis cache hit/miss ratio

**CloudWatch Alarms**:
```yaml
Alarms:
  - Name: HighCPU
    Metric: ECS CPU > 80%
    Duration: 5 minutes
    Action: Send SNS notification + Auto-scale

  - Name: DatabaseConnectionsHigh
    Metric: RDS connections > 80
    Duration: 2 minutes
    Action: Send SNS alert

  - Name: API5xxErrors
    Metric: ALB 5xx errors > 10 per minute
    Duration: 5 minutes
    Action: Send SNS alert to on-call engineer

  - Name: DiskSpaceLow
    Metric: RDS storage < 20%
    Action: Trigger storage auto-scaling
```

### 8.3 Application Performance Monitoring (APM)

**Option 1**: AWS X-Ray (Built-in, low cost)
- Request tracing
- Service map
- Performance bottleneck detection

**Option 2**: Third-party (Future)
- Datadog, New Relic (for advanced analytics)

---

## 9. CI/CD Pipeline (AWS CodePipeline)

### 9.1 Pipeline Flow

```
┌──────────────┐     ┌──────────────┐     ┌──────────────┐     ┌──────────────┐
│   GitHub     │────▶│ CodeBuild    │────▶│   ECR        │────▶│   ECS        │
│   (main)     │     │ (Build+Test) │     │ (Image Repo) │     │  (Deploy)    │
└──────────────┘     └──────────────┘     └──────────────┘     └──────────────┘
```

### 9.2 CodeBuild Configuration

**buildspec.yml**:
```yaml
version: 0.2

phases:
  pre_build:
    commands:
      - echo Logging in to Amazon ECR...
      - aws ecr get-login-password --region ap-south-1 | docker login --username AWS --password-stdin $ECR_REPO
      - COMMIT_HASH=$(echo $CODEBUILD_RESOLVED_SOURCE_VERSION | cut -c 1-7)
      - IMAGE_TAG=${COMMIT_HASH:=latest}

  build:
    commands:
      - echo Build started on `date`
      - dotnet restore
      - dotnet build --configuration Release
      - dotnet test --no-build --verbosity normal
      - docker build -t $ECR_REPO:$IMAGE_TAG .

  post_build:
    commands:
      - docker push $ECR_REPO:$IMAGE_TAG
      - echo Build completed on `date`
      - printf '[{"name":"api-container","imageUri":"%s"}]' $ECR_REPO:$IMAGE_TAG > imagedefinitions.json

artifacts:
  files: imagedefinitions.json
```

---

## 10. Disaster Recovery & Backup Strategy

### 10.1 Recovery Time Objective (RTO) & Recovery Point Objective (RPO)

| Component | RPO | RTO |
|-----------|-----|-----|
| Database | 5 minutes | 15 minutes |
| Application | 0 (stateless) | 5 minutes |
| Files (S3) | 0 (versioned) | Immediate |

### 10.2 Backup Strategy

**Database**:
- Automated snapshots: Daily at 2 AM IST
- Manual snapshots: Before major deployments
- Cross-region backup: Copy to `ap-southeast-1` (Singapore) weekly

**S3**:
- Versioning enabled
- Cross-region replication to `ap-southeast-1` for critical data

**Disaster Recovery Plan**:
1. Failover RDS to standby (Multi-AZ): ~2 minutes
2. Deploy ECS tasks in alternate AZ: ~5 minutes
3. Update Route 53 DNS if region-wide failure: ~10 minutes

---

## 11. Cost Estimation (Monthly)

### Initial Setup (Low Traffic: ~1000 patients/month)

| Service | Configuration | Cost (USD/month) |
|---------|--------------|------------------|
| ECS Fargate | 2 tasks (1 vCPU, 2GB) x 730 hrs | $70 |
| RDS PostgreSQL | db.t3.medium, Multi-AZ, 100GB | $120 |
| ElastiCache Redis | cache.t3.micro | $15 |
| S3 | 50 GB storage + requests | $5 |
| ALB | 1 ALB + data transfer | $20 |
| CloudWatch | Logs + Metrics | $10 |
| Data Transfer | 100 GB outbound | $10 |
| **Total** | | **~$250/month** |

### Production Scale (10,000 patients/month)

| Service | Configuration | Cost (USD/month) |
|---------|--------------|------------------|
| ECS Fargate | 5 tasks (2 vCPU, 4GB) x 730 hrs | $350 |
| RDS PostgreSQL | db.r6g.large, Multi-AZ, 500GB | $450 |
| ElastiCache Redis | cache.r6g.large | $150 |
| S3 | 500 GB storage + requests | $20 |
| ALB | 1 ALB + data transfer | $50 |
| CloudWatch | Logs + Metrics | $30 |
| Data Transfer | 500 GB outbound | $50 |
| **Total** | | **~$1,100/month** |

---

## 12. Security Best Practices

### 12.1 Network Security

**VPC Configuration**:
```
VPC: 10.0.0.0/16
├── Public Subnets (ALB)
│   ├── ap-south-1a: 10.0.1.0/24
│   └── ap-south-1b: 10.0.2.0/24
├── Private Subnets (ECS, RDS, Redis)
│   ├── ap-south-1a: 10.0.10.0/24
│   └── ap-south-1b: 10.0.11.0/24
└── Database Subnets
    ├── ap-south-1a: 10.0.20.0/24
    └── ap-south-1b: 10.0.21.0/24
```

**Security Groups**:
- **ALB-SG**: Allow 80, 443 from 0.0.0.0/0
- **ECS-SG**: Allow 8080 from ALB-SG only
- **RDS-SG**: Allow 5432 from ECS-SG only
- **Redis-SG**: Allow 6379 from ECS-SG only

### 12.2 IAM Roles

**ECS Task Role** (for S3 access):
```json
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Effect": "Allow",
      "Action": [
        "s3:PutObject",
        "s3:GetObject",
        "s3:DeleteObject"
      ],
      "Resource": "arn:aws:s3:::clinicms-production/*"
    },
    {
      "Effect": "Allow",
      "Action": [
        "secretsmanager:GetSecretValue"
      ],
      "Resource": "arn:aws:secretsmanager:ap-south-1:*:secret:clinicms/*"
    }
  ]
}
```

### 12.3 Compliance

- **Data Encryption**: At rest (RDS, S3, Redis) and in transit (TLS 1.2+)
- **Access Logging**: ALB access logs to S3
- **Audit Trail**: CloudTrail enabled for all API calls
- **Regular Patching**: Fargate auto-updates, RDS minor version auto-upgrade

---

## 13. Domain & DNS (Route 53)

### 13.1 DNS Records

```
clinicms.com                 A       -> CloudFront/ALB
api.clinicms.com             A       -> ALB
app.clinicms.com             A       -> CloudFront (React frontend)
staging-api.clinicms.com     A       -> Staging ALB
```

### 13.2 SSL/TLS Certificates (ACM)

**Certificate 1**: `*.clinicms.com` (wildcard)
- Validation: DNS validation
- Auto-renewal: Enabled

---

## 14. Deployment Checklist

### Pre-Production
- [ ] Set up VPC with public/private subnets
- [ ] Create RDS PostgreSQL instance
- [ ] Create ElastiCache Redis cluster
- [ ] Create S3 bucket with lifecycle policies
- [ ] Store secrets in AWS Secrets Manager
- [ ] Create ECR repository for Docker images
- [ ] Set up ECS cluster and task definition
- [ ] Configure ALB with target groups
- [ ] Set up CloudWatch log groups and alarms
- [ ] Configure Route 53 DNS records
- [ ] Request ACM SSL certificate
- [ ] Set up CI/CD pipeline (CodePipeline)

### Post-Deployment
- [ ] Run database migrations
- [ ] Seed initial data (admin user, drug master)
- [ ] Test health check endpoints
- [ ] Verify auto-scaling policies
- [ ] Test disaster recovery failover
- [ ] Load testing (50 concurrent users)
- [ ] Security audit (penetration testing)

---

## 15. Terraform Infrastructure as Code (IaC)

**Why Terraform?**
- Multi-cloud support (future Azure migration possible)
- State management
- Version control for infrastructure
- Easier to replicate environments (staging, production)

**Directory Structure**:
```
terraform/
├── modules/
│   ├── vpc/
│   ├── ecs/
│   ├── rds/
│   ├── s3/
│   └── alb/
├── environments/
│   ├── staging/
│   └── production/
├── main.tf
├── variables.tf
└── outputs.tf
```

---

## Summary

This AWS architecture provides:
- ✅ **High Availability**: Multi-AZ RDS, ECS across multiple AZs
- ✅ **Scalability**: Auto-scaling ECS tasks, RDS storage auto-scaling
- ✅ **Security**: Encryption, VPC isolation, IAM roles, Secrets Manager
- ✅ **Cost-Effective**: Start at $250/month, scale as needed
- ✅ **Disaster Recovery**: Automated backups, Multi-AZ failover
- ✅ **Mobile-Ready**: CloudFront CDN, S3 pre-signed URLs

**Next Steps**:
1. Set up .NET 8 Web API project structure (Clean Architecture)
2. Implement Entity Framework Core with PostgreSQL
3. Create Dockerfile for containerization
4. Set up GitHub repository and CI/CD pipeline
