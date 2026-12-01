# System Architecture

## 1. Domain-Driven Design (DDD) Strategy

The system is divided into **Bounded Contexts** to manage complexity. Initially, they coexist in a Modular Monolith, with clear boundaries to allow future extraction into microservices.

*   **Ordering Context**: Manages order lifecycle.
*   **Inventory Context**: Manages stock and reservations.
*   **Payment Context**: Simulates external gateways.
*   **Notification Context**: Handles async customer communication.

## 2. High-Level Architecture (Phase 1)

```mermaid
graph TD
    User((User)) -->|HTTPS| Nginx[Nginx Ingress / Edge]
    Nginx -->|HTTP| Kestrel[.NET API - Kestrel]
    
    subgraph Kubernetes Cluster
        Kestrel
        DB[(PostgreSQL)]
    end
    
    Kestrel -->|SQL| DB