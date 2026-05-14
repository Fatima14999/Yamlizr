#!/bin/bash

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

# Function to print colored output
print_error() {
    echo -e "${RED}❌ $1${NC}"
}

print_success() {
    echo -e "${GREEN}✅ $1${NC}"
}

print_info() {
    echo -e "${YELLOW}ℹ️  $1${NC}"
}

print_header() {
    echo -e "${YELLOW}$1${NC}"
}

# Check arguments
if [ $# -lt 4 ]; then
    print_error "Insufficient arguments"
    echo "Usage: ./install-and-run.sh <PAT> <Organization> <Project> <OutputDirectory>"
    echo ""
    echo "Example:"
    echo "  ./install-and-run.sh 'ghp_xxxx' 'https://dev.azure.com/myorg' 'MyProject' './output'"
    exit 1
fi

PAT_TOKEN="$1"
ORGANIZATION="$2"
PROJECT="$3"
OUTPUT_DIR="$4"

print_header "╔════════════════════════════════════════════════════════╗"
print_header "║        YAMLIZR - Azure DevOps Pipeline Converter       ║"
print_header "║                  Installation & Execution              ║"
print_header "╚════════════════════════════════════════════════════════╝"
echo ""

# Check .NET SDK
print_info "Checking .NET SDK installation..."
if ! command -v dotnet &> /dev/null; then
    print_error ".NET SDK not found. Please install .NET 8.0 or above"
    echo "Visit: https://dotnet.microsoft.com/download"
    exit 1
fi

DOTNET_VERSION=$(dotnet --version)
print_success ".NET SDK found: $DOTNET_VERSION"
echo ""

# Validate configuration
print_info "Validating configuration..."
if [ -z "$PAT_TOKEN" ]; then
    print_error "PAT Token is required"
    exit 1
fi

if [ -z "$ORGANIZATION" ]; then
    print_error "Organization URL is required"
    exit 1
fi

if [ -z "$PROJECT" ]; then
    print_error "Project name is required"
    exit 1
fi

if [ -z "$OUTPUT_DIR" ]; then
    print_error "Output directory is required"
    exit 1
fi

print_success "Configuration validated"
echo ""

print_header "📋 Configuration:"
echo "  Organization: $ORGANIZATION"
echo "  Project: $PROJECT"
echo "  Output Directory: $OUTPUT_DIR"
echo ""

# Build project
print_header "🔨 Building Yamlizr..."
if dotnet build -c Release > /dev/null 2>&1; then
    print_success "Build successful"
else
    print_error "Build failed"
    dotnet build -c Release
    exit 1
fi
echo ""

# Create NuGet package
print_header "📦 Creating NuGet package..."
if dotnet pack -c Release -o ./nupkg > /dev/null 2>&1; then
    print_success "Package created"
else
    print_error "Package creation failed"
    exit 1
fi
echo ""

# Install as global tool
print_header "📥 Installing Yamlizr as global tool..."
if dotnet tool install --global --add-source ./nupkg Yamlizr > /dev/null 2>&1; then
    print_success "Yamlizr installation completed"
else
    print_info "Updating existing Yamlizr installation..."
    dotnet tool update --global --add-source ./nupkg Yamlizr > /dev/null 2>&1
    print_success "Yamlizr updated"
fi
echo ""

# Run yamlizr
print_header "🚀 Running Yamlizr conversion..."
echo ""
yamlizr generate -pat "$PAT_TOKEN" -org "$ORGANIZATION" -proj "$PROJECT" -out "$OUTPUT_DIR"

if [ $? -eq 0 ]; then
    print_success "Conversion completed successfully!"
    echo ""
    print_header "📁 Output Structure:"
    echo "  $OUTPUT_DIR/"
    echo "  ├── AzureDevOpsBuilds/"
    echo "  │   └── [converted build YAMLs]"
    echo "  ├── AzureDevOpsReleases/"
    echo "  │   └── [converted release YAMLs]"
    echo "  └── Scenario3Unified/"
    echo "      └── [merged CI/CD YAMLs - READY TO USE]"
    echo ""
    print_success "All files ready for use!"
else
    print_error "Conversion failed. Please check the error messages above."
    exit 1
fi
