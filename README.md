# OrderApi & InventoryApi

Two .NET 9 microservices used to practice Docker, Kubernetes, CI/CD and Azure (ACR + AKS).

| Service | Description |
|---|---|
| OrderApi | CRUD API at `/api/orders`, EF Core + PostgreSQL, health at `/health` |
| InventoryApi | Minimal API at `/api/inventory`, health at `/health` |
| PostgreSQL | Data store for OrderApi |

## Run locally with Docker Compose
```
docker compose up --build
```
OrderApi: http://localhost:8080/api/orders

## Kubernetes
Manifests are in [k8s/](k8s). Copy `k8s/orderapi_secret.example.yaml` to `k8s/orderapi_secret.yaml` and set real values before applying.

## Roadmap
- [x] Dockerize both services
- [x] Kubernetes manifests (Minikube)
- [ ] Optimized, non-root Docker images
- [ ] Azure Container Registry
- [ ] GitHub Actions CI/CD
- [ ] Deploy to Azure Kubernetes Service
