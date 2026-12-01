# Architecture Decision Records (ADRs)

## 1. Reverse Proxy vs. Application Server
*   **Decision:** We will use Nginx (Ingress) as an Edge Server and Kestrel as the internal Application Server.
*   **Rationale:** Kestrel is optimized for executing .NET code but is not designed to handle public internet traffic, SSL termination, or DDoS attacks. Nginx acts as a secure front door, offloading these concerns and routing traffic to the correct microservice.

## 2. Data Consistency & Concurrency (Phase 3)
*   **Decision:** We will implement distributed locking using Redis to handle high-concurrency scenarios (e.g., two users buying the last item).
*   **Rationale:** To prevent overselling, we need to ensure serialized access to inventory updates. Redis provides the necessary speed and atomic operations for this, combined with optimistic concurrency in PostgreSQL.