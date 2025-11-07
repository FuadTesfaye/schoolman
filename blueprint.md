# School Management System - Blueprint

## 1. Overview

This document outlines the architecture, features, and implementation plan for the Ethiopian School Management System (SMS). The system is designed as a production-grade, offline-capable, and localized application to serve the needs of primary and secondary schools in Ethiopia.

The project follows a microservices architecture with a strong emphasis on clean code, separation of concerns (Onion Architecture), and modern DevOps practices.

**Core Tenets:**

*   **Scalability & Resilience:** Built on a microservices architecture, containerized with Docker, and orchestrated with Kubernetes.
*   **Maintainability:** Each microservice adheres to the Onion Architecture, ensuring a clean separation of concerns.
*   **Offline First:** Client applications are designed to be offline-capable, a critical feature for regions with intermittent connectivity.
*   **Localization:** Full support for English and Amharic languages.
*   **Extensibility:** The use of an adapter pattern for payments and an event-driven architecture allows for easy integration with new services.

## 2. Technical Decisions

*   **Linux UI Approach:** **Option 1: Avalonia UI.** We will use .NET MAUI for Windows, iOS, and Android, and create a separate Linux-native desktop client using Avalonia. Both clients will share the same core libraries (Domain, Application layers) to ensure business logic consistency. This approach is chosen for its stability, official support, and robust cross-platform capabilities on Linux.
*   **Data Store Strategy:** **Option B: Microservices-first (Hybrid).** Each microservice will own its own transactional database (PostgreSQL) to ensure data integrity and autonomy. Firebase Firestore will be used for what it excels at: user authentication, real-time client-side data synchronization for non-critical reads (e.g., announcements, timetables), and offline persistence. This hybrid model provides the ACID guarantees of a relational database with the flexibility and real-time capabilities of Firestore.
*   **Service Communication:** Asynchronous communication will be handled by **RabbitMQ** for reliability and decoupling. Synchronous internal communication will use gRPC for performance, while public-facing APIs will be RESTful.

## 3. Project Structure

The project will be organized into a monorepo with a top-level directory for each microservice, client application, and documentation.

```
/
├── services/
│   ├── StudentService/
│   │   ├── src/
│   │   │   ├── StudentService.Domain/
│   │   │   ├── StudentService.Application/
│   │   │   ├── StudentService.Infrastructure/
│   │   │   └── StudentService.API/
│   │   ├── tests/
│   │   ├── Dockerfile
│   │   └── ...
│   ├── TeacherService/
│   └── ... (other services)
├── clients/
│   ├── App.Core/ (Shared Domain/Application logic)
│   ├── App.MAUI/ (Windows, Android, iOS)
│   └── App.Avalonia/ (Linux)
├── docs/
│   ├── architecture.md
│   └── ...
├── ops/
│   ├── docker-compose.yml
│   └── ...
└── blueprint.md
```

## 4. Current Milestone: Initial Setup & Student Service

This is the initial step in building the School Management System.

### Plan:

1.  **Initialize Project Structure:** Create the initial directory structure for the `StudentService` microservice, following the Onion Architecture.
2.  **Define Domain Model:** Create the core `Student` entity and its associated value objects in the `StudentService.Domain` project.
3.  **Implement Application Logic:** Define the primary use cases (e.g., student registration) in the `StudentService.Application` project using the MediatR pattern.
4.  **Setup API Endpoint:** Expose the student registration functionality via a RESTful endpoint in the `StudentService.API` project.
5.  **Containerize the Service:** Create a `Dockerfile` for the `StudentService`.
6.  **Orchestrate for Local Development:** Create a `docker-compose.yml` file to run the `StudentService` along with a PostgreSQL database.
7.  **Create Mock Credentials:** Use mock credentials for services that require API keys for now.
