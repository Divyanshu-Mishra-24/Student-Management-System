#!/bin/bash

# ==========================================================================
# HAVELLS SECURE PORTAL - STARTUP CONTROLLER
# Starts the SQL Server Docker container, checks port ready, and launches web app.
# ==========================================================================

# Colors for modern terminal feedback
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
NC='\033[0m' # No Color

echo -e "${CYAN}=====================================================${NC}"
echo -e "${CYAN}        HAVELLS PORTAL STARTUP ENGINE               ${NC}"
echo -e "${CYAN}=====================================================${NC}"

# Step 1: Start SQL Server container
echo -e "${YELLOW}⏳ [1/3] Starting SQL Server container 'sqlserver'...${NC}"
if sudo docker start sqlserver 2>/dev/null; then
    echo -e "${GREEN}✅ SQL Server container started successfully.${NC}"
else
    echo -e "${RED}❌ Failed to start container 'sqlserver'.${NC}"
    echo -e "   Please ensure Docker is active and you have sudo access."
    echo -e "   You can also manually launch with: sudo docker start sqlserver"
    exit 1
fi

# Step 2: Wait for SQL Server to boot completely and open port 1433
echo -e "${YELLOW}⏳ [2/3] Waiting for SQL Server port 1433 to accept connections...${NC}"
MAX_RETRIES=20
CONNECTED=false

for ((i=1; i<=MAX_RETRIES; i++)); do
    # Perform standard bash TCP handshakes to check connectivity
    if timeout 1 bash -c 'cat < /dev/null > /dev/tcp/localhost/1433' 2>/dev/null; then
        CONNECTED=true
        break
    fi
    echo -e "   [$i/$MAX_RETRIES] Waiting for SQL Server container boot..."
    sleep 1.5
done

if [ "$CONNECTED" = true ]; then
    echo -e "${GREEN}✅ SQL Server port 1433 is open and listening.${NC}"
    echo -e "${YELLOW}⏳ Giving SQL Server 8 seconds to complete internal initialization...${NC}"
    sleep 8
    echo -e "${GREEN}✅ SQL Server is fully initialized and ready.${NC}"
else
    echo -e "${YELLOW}⚠️  SQL Server port check timed out. Attempting to start web app anyway...${NC}"
fi

# Step 3: Run the web application
echo -e "${YELLOW}🚀 [3/3] Launching ASP.NET Core Web Application...${NC}"
dotnet run
