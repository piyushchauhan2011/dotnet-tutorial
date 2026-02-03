# Deployment

## Learning Objectives

- Understand deployment options (Docker, Azure, AWS, etc.)
- Learn about Docker containers
- Master CI/CD pipelines
- Understand environment-specific configurations
- Learn about production best practices

## Key Concepts

### Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80
```

### CI/CD

- GitHub Actions
- Azure DevOps
- GitLab CI

### Environment Configuration

- Development
- Staging
- Production

## Examples

See the `examples/` folder for code demonstrations.

## Exercises

Practice exercises are in the `exercises/` folder.

## Further Reading

- [.NET Docker Images](https://hub.docker.com/_/microsoft-dotnet)
- [Deploy .NET apps](https://docs.microsoft.com/dotnet/core/deploying/)
