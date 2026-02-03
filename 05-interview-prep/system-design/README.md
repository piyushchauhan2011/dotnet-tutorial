# System Design Examples

## Common System Design Questions

### 1. Design a URL Shortener (like bit.ly)

**Requirements:**
- Shorten long URLs
- Redirect short URLs to original URLs
- Handle high traffic

**Components:**
- **API Service** - Handle shorten/redirect requests
- **Database** - Store URL mappings
- **Cache** - Redis for frequently accessed URLs
- **Load Balancer** - Distribute traffic

**Key Considerations:**
- URL encoding (base62)
- Collision handling
- Expiration policies
- Analytics tracking

### 2. Design a Chat System

**Requirements:**
- Real-time messaging
- Support multiple users
- Message history

**Components:**
- **WebSocket Server** - Real-time communication
- **Message Queue** - Handle message delivery
- **Database** - Store messages
- **Cache** - Active user sessions

**Key Considerations:**
- Scalability (horizontal scaling)
- Message ordering
- Delivery guarantees
- Presence indicators

### 3. Design a Distributed Cache

**Requirements:**
- High availability
- Low latency
- Data consistency

**Components:**
- **Cache Nodes** - Multiple cache servers
- **Consistent Hashing** - Distribute keys
- **Replication** - Data redundancy
- **Eviction Policy** - LRU, LFU

**Key Considerations:**
- Partitioning strategy
- Replication factor
- Cache invalidation
- Network partitioning

## Design Patterns for System Design

### 1. Load Balancing
- Distribute requests across multiple servers
- Types: Round-robin, Least connections, IP hash

### 2. Caching
- Store frequently accessed data
- Reduce database load
- Types: Application cache, CDN, Database cache

### 3. Database Sharding
- Partition data across multiple databases
- Horizontal scaling
- Shard key selection

### 4. Message Queues
- Asynchronous processing
- Decouple services
- Examples: RabbitMQ, Kafka, Azure Service Bus

### 5. Microservices
- Break application into small services
- Independent deployment
- Service communication (REST, gRPC)

## Scalability Concepts

### Horizontal vs Vertical Scaling
- **Horizontal** - Add more servers
- **Vertical** - Add more resources to existing server

### CAP Theorem
- **Consistency** - All nodes see same data
- **Availability** - System remains operational
- **Partition Tolerance** - System continues despite network failures

### Database Types
- **SQL** - Relational, ACID properties
- **NoSQL** - Document, Key-Value, Graph, Column-family

## Further Reading

- [System Design Primer](https://github.com/donnemartin/system-design-primer)
- [High Scalability](http://highscalability.com/)
