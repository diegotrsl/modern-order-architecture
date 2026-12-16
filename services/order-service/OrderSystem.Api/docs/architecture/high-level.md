# System Architecture

## 1. Domain-Driven Design (DDD) Strategy

The system is divided into **Bounded Contexts** to manage complexity. Initially, they coexist in a Modular Monolith, with clear boundaries to allow future extraction into microservices.

*   **Ordering Context**: Manages order lifecycle.
*   **Inventory Context**: Manages stock and reservations.
*   **Payment Context**: Simulates external gateways.
*   **Notification Context**: Handles async customer communication.

## 2. Current Deployment (Implemented)

The API runs in a local Kubernetes cluster (Docker Desktop) and is reached through `kubectl port-forward`. There is no Ingress or database yet.

```mermaid
graph TD
    subgraph Cluster[Kubernetes Cluster]
        Service["K8s Service: order-api-service (ClusterIP, 80 -> 8080)"]
        Service --> Pod1["Pod: order-api (Kestrel :8080)"]
        Service --> Pod2["Pod: order-api (Kestrel :8080)"]
    end

    Dev((Developer)) -->|kubectl port-forward :8080| Service
```

*   **Deployment:** 2 replicas with liveness and readiness probes on `/health` (see ADR 4).
*   **Service:** `ClusterIP`, so it is only reachable from inside the cluster or via port-forward.

## 3. Target Architecture (Phase 1)

```mermaid
graph TD
    subgraph Cluster[Kubernetes Cluster]
        Nginx[Nginx Ingress / Edge]
        Service[K8s Service]
        Nginx -->|HTTP| Service
        Service --> Pods["Pods: order-api (.NET API - Kestrel)"]
        Pods -->|SQL| DB[(PostgreSQL)]
    end

    User((User)) -->|HTTPS| Nginx
```

*   **Pending:** Nginx Ingress Controller (see ADR 1) and PostgreSQL.
