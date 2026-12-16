# Modern Order Architecture

A reference implementation of a modern, scalable, and resilient e-commerce order system. This project serves as a practical portfolio demonstrating Software Architecture principles, Domain-Driven Design (DDD), and Cloud-Native patterns.

## 🏗️ Architecture Evolution (The Journey)

This system is built iteratively to demonstrate architectural maturity. Instead of starting with a complex microservices sprawl, it begins as a well-structured Modular Monolith and evolves as the business needs demand.

*   **Phase 1: The Foundation (In Progress)** - Modular Monolith (.NET 10), Dockerized, Kubernetes deployment, PostgreSQL.
*   **Phase 2: Event-Driven Decoupling** - Introducing message brokers (RabbitMQ) for asynchronous communication.
*   **Phase 3: Polyglot Persistence** - Extracting bounded contexts and introducing NoSQL (MongoDB/Redis).
*   **Phase 4: Reliability & Zero Downtime** - Implementing Probes, handling concurrency, and database migrations safely.

## 🧠 Key Concepts Demonstrated

*   **Domain-Driven Design (DDD)**: Bounded Contexts, Value Objects, Ubiquitous Language.
*   **Cloud-Native**: Kubernetes (Deployments, Services, Ingress).
*   **Event-Driven Architecture**: Asynchronous messaging and eventual consistency.
*   **Reliability Engineering (SRE)**: Liveness/Readiness Probes, Rolling Updates.
*   **Containerization**: Multi-stage Docker builds for optimized, secure images.

## 🚀 Current Status & How to Run

The `OrderSystem.Api` is implemented, containerized, and currently running in a local Kubernetes cluster.

### Prerequisites
*   [.NET 10 SDK](https://dotnet.microsoft.com/download)
*   [Docker Desktop](https://www.docker.com/products/docker-desktop/) (with Kubernetes enabled)
*   [kubectl](https://kubernetes.io/docs/tasks/tools/)

### Running the Tests
```bash
dotnet test ModernOrderArchitecture.slnx
```

### Running Locally (Kubernetes)
To build the Docker image and deploy it to the local Kubernetes cluster:

```bash
# 1. Build the image locally
docker build -t order-system-api:v1 -f services/order-service/OrderSystem.Api/Dockerfile services/order-service/OrderSystem.Api

# 2. Apply the Kubernetes manifests
kubectl apply -f k8s/api-deployment.yaml
kubectl apply -f k8s/api-service.yaml

# 3. Test the API using port-forwarding
kubectl port-forward service/order-api-service 8080:80

# 4. Open your browser at http://localhost:8080/health