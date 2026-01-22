#!/bin/bash

# Clinic Management System - Start All Services
# This script starts both the .NET API backend and React UI frontend
# Usage: ./start-all.sh [Development|Staging|Production]

set -e

ENVIRONMENT="${1:-Development}"
PROJECT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
API_PROJECT="$PROJECT_ROOT/src/ClinicManagementSystem.API"
UI_PROJECT="$PROJECT_ROOT/src/ClinicManagementSystem.UI"
ENV_CONFIG="$PROJECT_ROOT/.env.config"
LOAD_ENV_SCRIPT="$PROJECT_ROOT/load-env.sh"

# Colors for output
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

echo -e "${BLUE}╔══════════════════════════════════════════════════════════════════════════════╗${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║     🚀 Clinic Management System - Starting Services                         ║${NC}"
echo -e "${BLUE}║     Environment: ${GREEN}$ENVIRONMENT${BLUE}                                              ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}╚══════════════════════════════════════════════════════════════════════════════╝${NC}"
echo ""

# Load environment variables
echo -e "${YELLOW}Loading environment configuration...${NC}"
source "$LOAD_ENV_SCRIPT" "$ENV_CONFIG" "$ENVIRONMENT"
echo -e "${GREEN}✅ Environment variables loaded${NC}"
echo ""

# Check if PostgreSQL is running
echo -e "${YELLOW}1️⃣  Checking PostgreSQL connection...${NC}"
if psql -U "$DB_USER" -h "$DB_HOST" -d "$DB_NAME" -c "SELECT 1" &>/dev/null; then
    echo -e "${GREEN}✅ PostgreSQL is running${NC}"
else
    echo -e "${RED}❌ PostgreSQL is not running or database not accessible${NC}"
    echo -e "${YELLOW}   Attempting to connect with default user...${NC}"
    if psql -U harveydevakumar -h localhost -c "SELECT 1" &>/dev/null; then
        echo -e "${YELLOW}   Setting up database for $ENVIRONMENT environment...${NC}"
        bash "$PROJECT_ROOT/setup-db-env.sh" "$ENVIRONMENT" "$ENV_CONFIG"
    else
        echo -e "${RED}   PostgreSQL is not running. Please start it first.${NC}"
        exit 1
    fi
fi
echo ""

# Function to cleanup and stop services on script exit
cleanup() {
    echo ""
    echo -e "${YELLOW}Stopping services...${NC}"
    if [ ! -z "$API_PID" ]; then
        echo -e "${YELLOW}Stopping API (PID: $API_PID)...${NC}"
        kill $API_PID 2>/dev/null || true
    fi
    if [ ! -z "$UI_PID" ]; then
        echo -e "${YELLOW}Stopping UI (PID: $UI_PID)...${NC}"
        kill $UI_PID 2>/dev/null || true
    fi
    echo -e "${GREEN}✅ Services stopped${NC}"
}

# Setup trap to cleanup on script exit
trap cleanup EXIT INT TERM

# Start API Backend
echo -e "${YELLOW}2️⃣  Starting .NET API Backend (Environment: $ENVIRONMENT)...${NC}"
cd "$API_PROJECT"
ASPNETCORE_ENVIRONMENT="$ENVIRONMENT" DB_HOST="$DB_HOST" DB_PORT="$DB_PORT" DB_NAME="$DB_NAME" \
DB_USER="$DB_USER" DB_PASSWORD="$DB_PASSWORD" JWT_SECRET="$JWT_SECRET" JWT_ISSUER="$JWT_ISSUER" \
JWT_AUDIENCE="$JWT_AUDIENCE" JWT_EXPIRATION_MINUTES="$JWT_EXPIRATION_MINUTES" \
JWT_REFRESH_TOKEN_EXPIRATION_DAYS="$JWT_REFRESH_TOKEN_EXPIRATION_DAYS" \
dotnet run > /tmp/clinicms-api.log 2>&1 &
API_PID=$!
echo -e "${GREEN}✅ API started (PID: $API_PID)${NC}"
echo -e "   📝 Logs: tail -f /tmp/clinicms-api.log"
echo ""

# Wait a bit for API to start
sleep 3

# Start UI Frontend
echo -e "${YELLOW}3️⃣  Starting React UI Frontend...${NC}"
cd "$UI_PROJECT"
VITE_API_URL="$API_URL" npm run dev > /tmp/clinicms-ui.log 2>&1 &
UI_PID=$!
echo -e "${GREEN}✅ UI started (PID: $UI_PID)${NC}"
echo -e "   📝 Logs: tail -f /tmp/clinicms-ui.log"
echo ""

echo -e "${BLUE}╔══════════════════════════════════════════════════════════════════════════════╗${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${GREEN}✅ Both services are running!${NC}"
echo ""
echo -e "${BLUE}║  🌐 Access Points:                                                           ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  Frontend UI:     ${GREEN}$UI_URL${BLUE}                                         ║${NC}"
echo -e "${BLUE}║  API:             ${GREEN}$API_URL${BLUE}                                         ║${NC}"
echo -e "${BLUE}║  API Swagger:     ${GREEN}$API_URL/swagger${BLUE}                                ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  🗄️  Database:                                                               ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  Host:            ${GREEN}$DB_HOST:$DB_PORT${BLUE}                                         ║${NC}"
echo -e "${BLUE}║  Database:        ${GREEN}$DB_NAME${BLUE}                                         ║${NC}"
echo -e "${BLUE}║  User:            ${GREEN}$DB_USER${BLUE}                                         ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  📋 Log Files:                                                               ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  API Logs:        ${YELLOW}tail -f /tmp/clinicms-api.log${BLUE}                              ║${NC}"
echo -e "${BLUE}║  UI Logs:         ${YELLOW}tail -f /tmp/clinicms-ui.log${BLUE}                               ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  Press Ctrl+C to stop both services                                          ║${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}╚══════════════════════════════════════════════════════════════════════════════╝${NC}"
echo ""

# Wait for both processes to complete (this will run until Ctrl+C)
wait
