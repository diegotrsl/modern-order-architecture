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

## 4. Health Checks & Probes (Implemented)
*   **Decision:** The API exposes a `/health` endpoint, used by both the `livenessProbe` and the `readinessProbe` in `k8s/api-deployment.yaml` (2 replicas).
*   **Rationale:** This is essential for Zero Downtime rolling updates. Kubernetes will only route traffic to a new Pod once the Readiness Probe reports success, ensuring a seamless transition for users.

## 5. Developer Experience (DX) Tooling
*   **Decision:** Adopt `k9s` for cluster visualization and `kubectx`/`kubens` for context switching.
*   **Rationale:** Managing Kubernetes with vanilla `kubectl` commands can be slow and error-prone. `k9s` provides real-time observability of Pods and logs, significantly reducing troubleshooting time. `kubectx` and `kubens` reduce the cognitive load when switching between multiple clusters and namespaces, preventing dangerous misconfigurations (e.g., deploying to the wrong environment).

## 6. Language Standard for Code
*   **Decision:** All code artifacts (identifiers, comments, commit messages, logs, error messages, and technical documentation) are written in English.
*   **Rationale:** English is the global standard in software engineering. It keeps the codebase consistent, accessible to any contributor, aligned with framework/library naming, and makes the Ubiquitous Language explicit in a single language instead of mixing translations.

## 7. Money and Price Value Objects
*   **Decision:** `Money` (amount + ISO 4217 currency) is a context-agnostic value object that allows negative amounts and forbids mixing currencies. `Price` wraps `Money` and adds the Ordering rule "a price is never negative".
*   **Rationale:** Negativity is a business rule of the context, not of money itself (an account balance can be negative; a product price cannot). Keeping `Money` generic avoids leaking Ordering rules into a reusable concept, while `Price` expresses the Ubiquitous Language and removes duplicated validations from entities. Both are implemented as `sealed record` types with get-only properties to get value equality while preventing `with` expressions from bypassing validation.

## 8. Unit Testing Strategy
*   **Decision:** Domain logic is covered by an xUnit project (`OrderSystem.Api.UnitTests`) placed as a sibling of the API project, mirroring its folder structure. Tests exercise behavior only through the public API of each aggregate (e.g., `OrderItem` rules are tested via `Order.AddItem`); `InternalsVisibleTo` is not used.
*   **Rationale:** The domain model is pure C# with no infrastructure dependencies, so it can be tested quickly without mocks. Keeping the tests outside the API folder prevents the API project (and the Docker build context) from compiling test code. Testing through the public API verifies only scenarios that can actually happen in production and keeps tests resilient to internal refactorings; needing to test an internal member directly is treated as a design smell.

## 9. Immutability Rules: `init` vs. Constructor
*   **Decision:** `init` accessors (optionally combined with `required`) are allowed only in data carriers without business invariants: API request/response DTOs, `Options` classes, and messages/events. Domain types never use `init`: Value Objects use a validating constructor (or factory) with get-only properties, and Entities use `private set` changed only through domain methods.
*   **Rationale:** Object initializers and `with` expressions assign `init` properties *after* the constructor runs, so constructor validation never sees those values. Restricting `init` to types that have no invariants keeps the readability benefit of `new X { A = 1 }` where it is safe, while guaranteeing that domain objects are always valid once created.

## 10. Domain Folder Organization by Aggregate
*   **Decision:** The `Domain` folder is organized by aggregate (`Domain/Orders/` holds `Order`, `OrderItem`, `OrderStatus`) instead of by technical type (`Entities/`, `ValueObjects/`, `Enums/`). Types shared by more than one aggregate of the same Bounded Context (`Money`, `Price`) live in `Domain/Common/`. Namespaces follow folders, and the test project mirrors the same structure.
*   **Rationale:** Grouping by aggregate keeps cohesive code together, makes the aggregate boundary visible in the structure ("Screaming Architecture"), keeps folders small as the domain grows, and makes extracting a module into a separate service a matter of moving a folder - aligned with the Modular Monolith roadmap. `Common` is internal to the Ordering context; it is not a Shared Kernel between contexts.