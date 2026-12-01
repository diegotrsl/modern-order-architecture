# System Evolution Roadmap

This project is built iteratively to demonstrate architectural maturity, moving from a simple setup to a highly resilient distributed system.

*   **Phase 1: Modular Monolith (Current)** - Single .NET application, PostgreSQL database, deployed to Kubernetes. Focus: Solid foundation and Kubernetes basics.
*   **Phase 2: Event-Driven Decoupling** - Extract Notification Context. Introduce RabbitMQ for asynchronous messaging.
*   **Phase 3: Polyglot Persistence & Concurrency** - Extract Inventory Context and introduce Redis for high-speed concurrency locks to prevent overselling.
*   **Phase 4: SRE & Zero Downtime** - Implement robust Liveness/Readiness probes and database migration strategies for seamless deployments.