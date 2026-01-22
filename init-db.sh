#!/bin/bash

# Database Initialization Script for Clinic Management System
# This script creates the database and applies all migrations including seed data

echo "🗄️  Clinic Management System - Database Initialization"
echo "=================================================="
echo ""

PROJECT_PATH="/Users/harveydevakumar/projects/ClinicManagementSystem"
INFRASTRUCTURE_PROJECT="src/ClinicManagementSystem.Infrastructure"

# Check if PostgreSQL is running
echo "1️⃣  Checking PostgreSQL connection..."
if psql -U harveydevakumar -d clinicms -c "SELECT NOW();" > /dev/null 2>&1; then
    echo "✅ PostgreSQL is running"
else
    echo "❌ PostgreSQL is not running or not accessible"
    echo "   Please ensure PostgreSQL is running on localhost:5432"
    exit 1
fi

echo ""
echo "2️⃣  Navigating to project directory..."
cd "$PROJECT_PATH" || exit 1
echo "✅ Current directory: $(pwd)"

echo ""
echo "3️⃣  Applying database migrations..."
echo "   This will:"
echo "   - Create all database tables"
echo "   - Seed 50+ RBAC permissions"
echo "   - Create system and tenant-specific roles"
echo "   - Create test tenant 'City Medical Center'"
echo ""

dotnet ef database update --project "$INFRASTRUCTURE_PROJECT"

if [ $? -eq 0 ]; then
    echo ""
    echo "✅ Database initialization completed successfully!"
    echo ""
    echo "📊 Seeded Data Summary:"
    echo "   - Tenant: City Medical Center"
    echo "   - Roles: 6 System + 5 Tenant-specific = 11 total"
    echo "   - Permissions: 50+"
    echo "   - Tenant ID: 10000000-0000-0000-0000-000000000001"
    echo ""
    echo "🚀 Next Steps:"
    echo "   1. Start API:  dotnet run --project src/ClinicManagementSystem.API"
    echo "   2. Start UI:   cd src/ClinicManagementSystem.UI && npm run dev"
    echo "   3. Create users via API: /auth/register endpoint"
    echo "   4. Access UI: http://localhost:5173"
    echo ""
    echo "📖 See DATABASE-INITIALIZATION.md for more details"
else
    echo ""
    echo "❌ Database initialization failed!"
    echo "   Check the error messages above"
    exit 1
fi
