#!/bin/bash

# Clinic Management System - Environment Configuration Loader
# This script parses the .env.config file and exports environment variables

CONFIG_FILE="${1:-.env.config}"
ENVIRONMENT="${2:-Development}"

if [ ! -f "$CONFIG_FILE" ]; then
    echo "Error: Configuration file '$CONFIG_FILE' not found"
    exit 1
fi

# Parse the configuration file and export variables for the specified environment
# This is a simple INI parser for bash
export_env_vars() {
    local env_section="[$1]"
    local in_section=0
    
    while IFS='=' read -r key value; do
        # Trim whitespace
        key=$(echo "$key" | xargs)
        value=$(echo "$value" | xargs)
        
        # Skip comments and empty lines
        [[ "$key" =~ ^#.*$ ]] && continue
        [[ -z "$key" ]] && continue
        
        # Check for section header
        if [[ "$key" == "["* ]]; then
            if [ "$key" = "$env_section" ]; then
                in_section=1
            else
                in_section=0
            fi
            continue
        fi
        
        # Export variables from the active section
        if [ $in_section -eq 1 ] && [ ! -z "$key" ]; then
            export "$key=$value"
        fi
    done < "$CONFIG_FILE"
}

export_env_vars "$ENVIRONMENT"
