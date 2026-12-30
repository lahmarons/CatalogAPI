# CatalogAPI

API de catalogue de produits en .NET 9, avec sa base SQL Server, ses tests et son intégration
continue. TP DevOps, EPI Sousse, décembre 2026.

![CI](https://github.com/lahmarons/CatalogAPI/actions/workflows/ci-cd.yml/badge.svg)

## Lancer avec Docker

```bash
git clone https://github.com/lahmarons/CatalogAPI.git
cd CatalogAPI
cp .env.example .env             # changer le mot de passe
docker network create catalog-net
docker compose up -d --build
```

L'API répond sur `http://localhost:5010` (port réglable avec `API_PORT`). Elle démarre quand SQL
Server est prêt, grâce à un contrôle de santé.

## Routes

| Méthode | Route | Rôle |
|---|---|---|
| `GET` | `/health` | État de l'API |
| `GET` | `/api/get-all-products` | Lister les produits |
| `GET` | `/api/get-product/{id}` | Lire un produit |
| `POST` | `/api/create-product` | Créer un produit |
| `DELETE` | `/api/products/{id}` | Supprimer un produit |

## Tests

```bash
dotnet test tests/ProductCatalog.Tests
```

Deux fichiers : tests unitaires et tests d'intégration. GitHub Actions compile et les exécute à chaque
push et à chaque pull request.
