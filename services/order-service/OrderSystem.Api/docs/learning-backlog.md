# Learning Backlog & Knowledge Tracker

This document tracks concepts, patterns, and technologies explored during this project. 
*Legend: `[x]` = Introduced/Discussed | `[ ]` = To Deep Dive / Practice*

<details>
<summary><b>🐳 Containerization & Docker</b></summary>

- [x] Docker Desktop & WSL 2 Integration
- [x] Image vs. Container (Core Concepts)
- [x] Writing a `Dockerfile` (Multi-stage builds, optimizing image size)
- [ ] `.dockerignore` (Best practices)
- [ ] Docker Compose (For local multi-container testing)
- [ ] Container Registries (Docker Hub, Azure Container Registry)
- [x] Image Tagging Strategies (Semantic Versioning, `latest` tag risks)
</details>

<details>
<summary><b>🏗️ Software Architecture & Patterns</b></summary>

- <details>
  <summary><b>Domain-Driven Design (DDD)</b></summary>

  - [x] Bounded Contexts (Strategic Design)
  - [x] Value Objects (Immutability, business rules in constructors) - *Implemented: `Money`, `Price`*
  - [x] Primitive Obsession (Replacing `decimal` with domain types)
  - [ ] Entities & Aggregates (Root entities, invariants)
  - [x] Ubiquitous Language (Applying it in code - e.g., `Price` vs. generic `Money`)
  - [ ] Shared Kernel (Sharing types like `Money` across contexts and its coupling trade-offs)
  - [ ] Event Storming & Domain Storytelling (Discovery techniques)
  </details>
- [ ] Monolith vs. Microservices (Trade-offs analysis)
- [ ] Clean Architecture (Domain/Application/Infrastructure projects, the Dependency Rule)
- [x] Folder Organization by Aggregate vs. by Technical Type (Screaming Architecture)
- [ ] Architecture Documentation (C4 Model, arc42, current vs. target diagrams)
- <details>
  <summary><b>Distributed Systems & Consistency</b></summary>

  - [ ] CAP Theorem (Consistency, Availability, Partition Tolerance)
  - [ ] Eventual Consistency (Consistency across aggregates/services over time)
  - [ ] Event-Driven Architecture (EDA)
  - [ ] Saga Pattern (Distributed transactions, compensating transactions, e.g., partial cancellation + refund)
  - [ ] Outbox Pattern (Reliable event publishing)
  - [ ] Idempotency (Preventing duplicate operations)
  - [ ] Optimistic vs. Pessimistic Concurrency Control
  - [ ] Event Sourcing (Storing state as a sequence of immutable events)
  </details>
- <details>
  <summary><b>API Design & Versioning</b></summary>

  - [ ] API Versioning Strategies (URI Path, Query Params, Headers)
  - [ ] Backward Compatibility (Non-breaking vs Breaking changes)
  - [ ] API Deprecation Policies
  </details>
- [x] Database per Service Pattern (Concept)
- [ ] Dependency Injection (ASP.NET Core container, service lifetimes: Transient/Scoped/Singleton)
</details>

<details>
<summary><b>🧪 Testing</b></summary>

- [x] Unit Testing the Domain (xUnit, `[Fact]` vs. `[Theory]`, Arrange-Act-Assert)
- [ ] Test Pyramid (Unit vs. Integration vs. End-to-End)
- [ ] Integration Tests for APIs (`WebApplicationFactory`)
- [ ] Testcontainers (Real PostgreSQL in tests)
- [ ] Test Doubles (Mocks, Stubs, Fakes - and when *not* to use them)
- [x] Classical (Detroit) vs. London (Mockist) School of Unit Testing
</details>

<details>
<summary><b>☁️ Infrastructure & Kubernetes</b></summary>

- <details>
  <summary><b>Kubernetes Core Objects</b></summary>

  - [x] Pods
  - [x] Deployments
  - [x] Services
    - [x] Service Types (ClusterIP, NodePort, LoadBalancer)
  </details>
- <details>
  <summary><b>Networking & Traffic</b></summary>

  - [x] Edge Computing & Reverse Proxies (Nginx vs. Kestrel)
  - [ ] Ingress Controllers (Advanced Routing)
  </details>
- <details>
  <summary><b>Deployment Strategies</b></summary>

  - [x] Rolling Updates & Rollbacks
  - [x] Liveness & Readiness Probes (SRE concepts - *Implemented*)
  - [ ] **Zero Downtime Deployments with Stateful Components** (DB migrations, backward compatibility)
  </details>
- <details>
  <summary><b>Configuration & State</b></summary>

  - [ ] ConfigMaps and Secrets (Externalized Configuration)
  - [ ] Persistent Volumes (PV) and Persistent Volume Claims (PVC)
  - [ ] StatefulSets (Running Databases in K8s)
  </details>
</details>

<details>
<summary><b>📨 Messaging & Brokers</b></summary>

- [ ] Publish/Subscribe (Pub/Sub) vs. Point-to-Point
- [ ] RabbitMQ (Queues, complex routing, task distribution)
- [ ] Apache Kafka (Event streaming, high throughput, replayability)
- [ ] Azure Service Bus (Managed enterprise messaging)
</details>

<details>
<summary><b>🗄️ Databases (Polyglot Persistence)</b></summary>

- [ ] PostgreSQL (Relational, ACID, transactional integrity)
- [ ] MongoDB (Document store, flexible schema)
- [ ] Redis (In-memory cache, distributed locking, pub/sub)
</details>

<details>
<summary><b>🛠️ DevOps, CI/CD & Git</b></summary>

- <details>
  <summary><b>Git Commands</b></summary>

  - [x] Git Bisect (Binary search for bug introduction)
  - [x] Git Revert (Safe undo)
  </details>
- <details>
  <summary><b>Commit Standards</b></summary>

  - [x] Conventional Commits (feat, fix, chore, docs)
  </details>
- <details>
  <summary><b>Developer Tooling (DX)</b></summary>

  - [x] `k9s` (Terminal UI for K8s management)
  - [x] `kubectx` / `kubens` (Fast context and namespace switching)
  </details>
- <details>
  <summary><b>Pipelines & Automation</b></summary>

  - [ ] CI/CD Pipelines for Kubernetes (GitHub Actions)
  - [ ] GitOps (ArgoCD / Flux)
  </details>
</details>