# Architecture Decision Records (ADRs)

## 1. Reverse Proxy vs. Application Server
*   **Decision:** We will use Nginx (Ingress) as an Edge Server and Kestrel as the internal Application Server.
*   **Rationale:** Kestrel is optimized for executing .NET code but is not designed to handle public internet traffic, SSL termination, or DDoS attacks. Nginx acts as a secure front door, offloading these concerns and routing traffic to the correct microservice.

## 2. Data Consistency & Concurrency (Phase 3)
*   **Decision:** We will implement distributed locking using Redis to handle high-concurrency scenarios (e.g., two users buying the last item).
*   **Rationale:** To prevent overselling, we need to ensure serialized access to inventory updates. Redis provides the necessary speed and atomic operations for this, combined with optimistic concurrency in PostgreSQL.

## 3. Docker Multi-stage Build Strategy (Implemented)
*   **Decision:** We use a multi-stage Dockerfile (build stage with .NET SDK, runtime stage with ASP.NET Runtime) for the Order API.
*   **Rationale:** This drastically reduces the final image size by excluding the SDK and compilation tools. It also improves security by minimizing the attack surface (no compilers in production) and speeds up Kubernetes deployments due to smaller image pulls.

## 4. Health Checks & Probes (Planned for K8s Deployment)
*   **Decision:** The API exposes a `/health` endpoint. We will configure `livenessProbe` and `readinessProbe` in the upcoming Kubernetes Deployment YAML.
*   **Rationale:** This is essential for Zero Downtime rolling updates. Kubernetes will only route traffic to a new Pod once the Readiness Probe reports success, ensuring a seamless transition for users.

## 5. Developer Experience (DX) Tooling
*   **Decision:** Adopt `k9s` for cluster visualization and `kubectx`/`kubens` for context switching.
*   **Rationale:** Managing Kubernetes with vanilla `kubectl` commands can be slow and error-prone. `k9s` provides real-time observability of Pods and logs, significantly reducing troubleshooting time. `kubectx` and `kubens` reduce the cognitive load when switching between multiple clusters and namespaces, preventing dangerous misconfigurations (e.g., deploying to the wrong environment).