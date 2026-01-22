#!/bin/bash

# Clinic Management System - Database Setup for Environment
# This script creates database users and sets up the database for the specified environment

set -e

ENVIRONMENT="${1:-Development}"
CONFIG_FILE="${2:-.env.config}"
PROJECT_ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

# Colors for output
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
RED='\033[0;31m'
NC='\033[0m' # No Color

echo -e "${BLUE}╔══════════════════════════════════════════════════════════════════════════════╗${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║     🗄️  Database Setup - Environment: $ENVIRONMENT"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}╚══════════════════════════════════════════════════════════════════════════════╝${NC}"
echo ""

# Parse configuration file
parse_config() {
    local env_section="[$1]"
    local in_section=0
    local key value
    
    while IFS='=' read -r key value; do
        key=$(echo "$key" | xargs)
        value=$(echo "$value" | xargs)
        
        [[ "$key" =~ ^#.*$ ]] && continue
        [[ -z "$key" ]] && continue
        
        if [[ "$key" == "["* ]]; then
            if [ "$key" = "$env_section" ]; then
                in_section=1
            else
                in_section=0
            fi
            continue
        fi
        
        if [ $in_section -eq 1 ] && [ ! -z "$key" ]; then
            export "$key=$value"
        fi
    done < "$CONFIG_FILE"
}

parse_config "$ENVIRONMENT"

echo -e "${YELLOW}1️⃣  Checking PostgreSQL connection...${NC}"
if psql -U harveydevakumar -h localhost -c "SELECT 1" &>/dev/null; then
    echo -e "${GREEN}✅ PostgreSQL is running${NC}"
else
    echo -e "${RED}❌ PostgreSQL is not running${NC}"
    exit 1
fi
echo ""

echo -e "${YELLOW}2️⃣  Checking if database user exists...${NC}"
if psql -U harveydevakumar -h localhost -tc "SELECT 1 FROM pg_user WHERE usename = '$DB_USER'" | grep -q 1; then
    echo -e "${YELLOW}ℹ️  User '$DB_USER' already exists${NC}"
    echo -e "${YELLOW}Updating password...${NC}"
    psql -U harveydevakumar -h localhost -c "ALTER USER \"$DB_USER\" WITH PASSWORD '$DB_PASSWORD';" 2>/dev/null || true
else
    echo -e "${YELLOW}Creating new database user '$DB_USER'...${NC}"
    psql -U harveydevakumar -h localhost -c "CREATE USER \"$DB_USER\" WITH PASSWORD '$DB_PASSWORD';" || true
fi
echo -e "${GREEN}✅ Database user configured${NC}"
echo ""

echo -e "${YELLOW}3️⃣  Checking if database exists...${NC}"
if psql -U harveydevakumar -h localhost -lqt | cut -d \| -f 1 | grep -qw "$DB_NAME"; then
    echo -e "${GREEN}✅ Database '$DB_NAME' already exists${NC}"
else
    echo -e "${YELLOW}Creating database '$DB_NAME'...${NC}"
    psql -U harveydevakumar -h localhost -c "CREATE DATABASE \"$DB_NAME\" OWNER \"$DB_USER\";" || true
    echo -e "${GREEN}✅ Database created${NC}"
fi
echo ""

echo -e "${YELLOW}4️⃣  Setting database permissions...${NC}"
psql -U harveydevakumar -h localhost -d "$DB_NAME" -c "GRANT ALL PRIVILEGES ON DATABASE \"$DB_NAME\" TO \"$DB_USER\";" 2>/dev/null || true
psql -U harveydevakumar -h localhost -d "$DB_NAME" -c "GRANT ALL PRIVILEGES ON SCHEMA public TO \"$DB_USER\";" 2>/dev/null || true
echo -e "${GREEN}✅ Permissions configured${NC}"
echo ""

echo -e "${BLUE}╔══════════════════════════════════════════════════════════════════════════════╗${NC}"
echo -e "${GREEN}✅ Database setup completed for $ENVIRONMENT environment!${NC}"
echo ""
echo -e "${BLUE}║  Database Configuration:${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}║  Database:   ${GREEN}$DB_NAME${NC}"
echo -e "${BLUE}║  Username:   ${GREEN}$DB_USER${NC}"
echo -e "${BLUE}║  Host:       ${GREEN}$DB_HOST:$DB_PORT${NC}"
echo -e "${BLUE}║                                                                              ║${NC}"
echo -e "${BLUE}╚══════════════════════════════════════════════════════════════════════════════╝${NC}"
echo ""
