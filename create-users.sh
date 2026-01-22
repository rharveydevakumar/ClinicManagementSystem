#!/bin/bash

# Clinic Management System - Create Initial Users
# This script creates SuperAdmin and test users in the database

set -e

PROJECT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ENV_CONFIG="$PROJECT_ROOT/.env.config"
LOAD_ENV_SCRIPT="$PROJECT_ROOT/load-env.sh"

ENVIRONMENT="${1:-Development}"
API_URL="${2:-http://localhost:5025/api}"

# Colors for output
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

echo -e "${BLUE}╔══════════════════════════════════════════════════════════════════════════════╗${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║     👤 Clinic Management System - Create Initial Users                      ║${NC}"
echo -e "${BLUE}║     Environment: ${GREEN}$ENVIRONMENT${BLUE}                                              ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}╚══════════════════════════════════════════════════════════════════════════════╝${NC}"
echo ""

# Wait for API to be ready
echo -e "${YELLOW}Waiting for API to be ready...${NC}"
max_attempts=30
attempt=0

while [ $attempt -lt $max_attempts ]; do
    if curl -s "$API_URL/auth/register" >/dev/null 2>&1; then
        echo -e "${GREEN}✅ API is ready${NC}"
        break
    fi
    attempt=$((attempt + 1))
    echo -e "${YELLOW}Attempt $attempt/$max_attempts - API not ready yet...${NC}"
    sleep 2
done

if [ $attempt -eq $max_attempts ]; then
    echo -e "${RED}❌ API failed to start after 60 seconds${NC}"
    echo -e "${YELLOW}Make sure the API is running: ./start-all.sh $ENVIRONMENT${NC}"
    exit 1
fi
echo ""

# SuperAdmin User
SUPERADMIN_EMAIL="superadmin@clinicms.local"
SUPERADMIN_PASSWORD="SuperAdmin@2026!Secure"
SUPERADMIN_FIRST_NAME="Super"
SUPERADMIN_LAST_NAME="Admin"

# Test Hospital Admin User
ADMIN_EMAIL="admin@citymedical.local"
ADMIN_PASSWORD="AdminCity@2026!Secure"
ADMIN_FIRST_NAME="John"
ADMIN_LAST_NAME="Administrator"

# Test Doctor User
DOCTOR_EMAIL="doctor@citymedical.local"
DOCTOR_PASSWORD="DoctorCity@2026!Secure"
DOCTOR_FIRST_NAME="Dr. Sarah"
DOCTOR_LAST_NAME="Smith"

# Test Receptionist User
RECEPTIONIST_EMAIL="receptionist@citymedical.local"
RECEPTIONIST_PASSWORD="ReceptionCity@2026!Secure"
RECEPTIONIST_FIRST_NAME="Emily"
RECEPTIONIST_LAST_NAME="Johnson"

echo -e "${YELLOW}1️⃣  Creating SuperAdmin User...${NC}"
echo -e "   Email: ${GREEN}$SUPERADMIN_EMAIL${NC}"
echo -e "   Password: ${GREEN}$SUPERADMIN_PASSWORD${NC}"

RESPONSE=$(curl -s -X POST "$API_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$SUPERADMIN_EMAIL\",
    \"password\": \"$SUPERADMIN_PASSWORD\",
    \"confirmPassword\": \"$SUPERADMIN_PASSWORD\",
    \"firstName\": \"$SUPERADMIN_FIRST_NAME\",
    \"lastName\": \"$SUPERADMIN_LAST_NAME\",
    \"phone\": \"+1-800-SUPERADMIN\",
    \"clinicName\": \"System Administrator\",
    \"subscriptionPlan\": \"Enterprise\"
  }")

if echo "$RESPONSE" | grep -q '"isSuccess":true'; then
    echo -e "${GREEN}✅ SuperAdmin user created successfully${NC}"
else
    echo -e "${YELLOW}⚠️  Response: $RESPONSE${NC}"
fi
echo ""

echo -e "${YELLOW}2️⃣  Creating Hospital Admin User...${NC}"
echo -e "   Email: ${GREEN}$ADMIN_EMAIL${NC}"
echo -e "   Password: ${GREEN}$ADMIN_PASSWORD${NC}"

RESPONSE=$(curl -s -X POST "$API_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$ADMIN_EMAIL\",
    \"password\": \"$ADMIN_PASSWORD\",
    \"confirmPassword\": \"$ADMIN_PASSWORD\",
    \"firstName\": \"$ADMIN_FIRST_NAME\",
    \"lastName\": \"$ADMIN_LAST_NAME\",
    \"phone\": \"+1-555-ADMIN\",
    \"clinicName\": \"City Medical Center\",
    \"subscriptionPlan\": \"Professional\"
  }")

if echo "$RESPONSE" | grep -q '"isSuccess":true'; then
    echo -e "${GREEN}✅ Hospital Admin user created successfully${NC}"
else
    echo -e "${YELLOW}⚠️  Response: $RESPONSE${NC}"
fi
echo ""

echo -e "${YELLOW}3️⃣  Creating Doctor User...${NC}"
echo -e "   Email: ${GREEN}$DOCTOR_EMAIL${NC}"
echo -e "   Password: ${GREEN}$DOCTOR_PASSWORD${NC}"

RESPONSE=$(curl -s -X POST "$API_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$DOCTOR_EMAIL\",
    \"password\": \"$DOCTOR_PASSWORD\",
    \"confirmPassword\": \"$DOCTOR_PASSWORD\",
    \"firstName\": \"$DOCTOR_FIRST_NAME\",
    \"lastName\": \"$DOCTOR_LAST_NAME\",
    \"phone\": \"+1-555-DOCTOR\",
    \"clinicName\": \"City Medical Center\",
    \"subscriptionPlan\": \"Professional\"
  }")

if echo "$RESPONSE" | grep -q '"isSuccess":true'; then
    echo -e "${GREEN}✅ Doctor user created successfully${NC}"
else
    echo -e "${YELLOW}⚠️  Response: $RESPONSE${NC}"
fi
echo ""

echo -e "${YELLOW}4️⃣  Creating Receptionist User...${NC}"
echo -e "   Email: ${GREEN}$RECEPTIONIST_EMAIL${NC}"
echo -e "   Password: ${GREEN}$RECEPTIONIST_PASSWORD${NC}"

RESPONSE=$(curl -s -X POST "$API_URL/auth/register" \
  -H "Content-Type: application/json" \
  -d "{
    \"email\": \"$RECEPTIONIST_EMAIL\",
    \"password\": \"$RECEPTIONIST_PASSWORD\",
    \"confirmPassword\": \"$RECEPTIONIST_PASSWORD\",
    \"firstName\": \"$RECEPTIONIST_FIRST_NAME\",
    \"lastName\": \"$RECEPTIONIST_LAST_NAME\",
    \"phone\": \"+1-555-RECEPTION\",
    \"clinicName\": \"City Medical Center\",
    \"subscriptionPlan\": \"Professional\"
  }")

if echo "$RESPONSE" | grep -q '"isSuccess":true'; then
    echo -e "${GREEN}✅ Receptionist user created successfully${NC}"
else
    echo -e "${YELLOW}⚠️  Response: $RESPONSE${NC}"
fi
echo ""

echo -e "${BLUE}╔══════════════════════════════════════════════════════════════════════════════╗${NC}"
echo -e "${GREEN}✅ User creation completed!${NC}"
echo ""
echo -e "${BLUE}║  🔐 Test Credentials:${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  SuperAdmin:${NC}"
echo -e "${BLUE}║    Email:    ${GREEN}$SUPERADMIN_EMAIL${BLUE}                                ║${NC}"
echo -e "${BLUE}║    Password: ${GREEN}$SUPERADMIN_PASSWORD${BLUE}                          ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  Hospital Admin (City Medical Center):${NC}"
echo -e "${BLUE}║    Email:    ${GREEN}$ADMIN_EMAIL${BLUE}                           ║${NC}"
echo -e "${BLUE}║    Password: ${GREEN}$ADMIN_PASSWORD${BLUE}                      ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  Doctor (City Medical Center):${NC}"
echo -e "${BLUE}║    Email:    ${GREEN}$DOCTOR_EMAIL${BLUE}                            ║${NC}"
echo -e "${BLUE}║    Password: ${GREEN}$DOCTOR_PASSWORD${BLUE}                      ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  Receptionist (City Medical Center):${NC}"
echo -e "${BLUE}║    Email:    ${GREEN}$RECEPTIONIST_EMAIL${BLUE}                     ║${NC}"
echo -e "${BLUE}║    Password: ${GREEN}$RECEPTIONIST_PASSWORD${BLUE}                 ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  🌐 Access UI:${NC}"
echo -e "${BLUE}║    http://localhost:5173${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}╚══════════════════════════════════════════════════════════════════════════════╝${NC}"
echo ""
