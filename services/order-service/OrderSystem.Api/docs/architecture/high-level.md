# System Architecture

## 1. Domain-Driven Design (DDD) Strategy

The system is divided into **Bounded Contexts** to manage complexity. Initially, they coexist in a Modular Monolith, with clear boundaries to allow future extraction into microservices.

*   **Ordering Context**: Manages order lifecycle.
*   **Inventory Context**: Manages stock and reservations.
*   **Payment Context**: Simulates external gateways.
*   **Notification Context**: Handles async customer communication.

## 2. High-Level Architecture (Phase 1 - In Progress)

```mermaid
graph TD
    User((User)) -->|HTTPS| Nginx[Nginx Ingress / Edge]
    Nginx -->|HTTP| Service[K8s Service]
    
    subgraph Kubernetes Cluster
        Service --> Pod[Pod: order-api]
        
        subgraph Pod
            Docker[Docker Container]
            Kestrel[.NET API - Kestrel]
            Docker --- Kestrel
        end
        
        Kestrel -->|SQL| DB[(PostgreSQL)]
    end