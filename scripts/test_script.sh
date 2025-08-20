#!/bin/bash
echo "Testing Parallel gRPC Requests"
echo "================================"

# Configuration
GRPC_ENDPOINT="localhost:5095"
CONCURRENT_REQUESTS=50
CODES_PER_REQUEST=30
PROTO_FILE="../Service/src/DiscountCodeService.Api/Protos/discount_code_service.proto"

echo "Testing $CONCURRENT_REQUESTS concurrent requests with $CODES_PER_REQUEST codes each"
echo "Target: $GRPC_ENDPOINT"
echo ""

# Check if proto file exists
if [ ! -f "$PROTO_FILE" ]; then
    echo "❌ Proto file not found: $PROTO_FILE"
    echo "Run this script from the project root directory"
    exit 1
fi

# Install grpcurl if not present
if ! command -v grpcurl &> /dev/null; then
    echo "❌ grpcurl not found. Install first!"
    echo "LATEST_URL=$(curl -s https://api.github.com/repos/fullstorydev/grpcurl/releases/latest | grep "browser_download_url.*linux.*x86_64" | cut -d '"' -f 4)"
    echo "curl -L "$LATEST_URL" | tar xz"
    echo "sudo mv grpcurl /usr/local/bin/"
    echo "sudo chmod +x /usr/local/bin/grpcurl"
    exit 1
fi

# Function to make a gRPC request
make_request() {
    local request_id=$1
    echo "📡 Request $request_id starting..."
    
    start_time=$(date +%s%N)
    response=$(grpcurl -plaintext -proto "$PROTO_FILE" \
        -d "{\"count\": $CODES_PER_REQUEST, \"length\": 8}" \
        $GRPC_ENDPOINT discountcode.v1.DiscountCodeService/GenerateCodes 2>&1)
    end_time=$(date +%s%N)
    
    duration=$(( (end_time - start_time) / 1000000 ))
    
    if echo "$response" | grep -q '"result": true'; then
        echo "✅ Request $request_id completed in ${duration}ms - Generated codes successfully"
    else
        echo "❌ Request $request_id failed in ${duration}ms"
        echo "   Error: $response"
    fi
}

echo "🏁 Starting parallel requests..."
start_total=$(date +%s)

for i in $(seq 1 $CONCURRENT_REQUESTS); do
    make_request $i &
done

wait

end_total=$(date +%s)
total_duration=$((end_total - start_total))

echo "------------------------------------------------------------------"
echo "📊 Results:"
echo "   Total time: ${total_duration}s"
echo "   Concurrent requests: $CONCURRENT_REQUESTS"
echo "   Total codes requested: $((CONCURRENT_REQUESTS * CODES_PER_REQUEST))"
echo "------------------------------------------------------------------"
echo "✅ Parallel processing test completed!"