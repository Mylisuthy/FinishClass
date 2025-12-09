
## Project Creation Commands (Reference)

For reference, here are the commands used to create the Clean Architecture solution structure:

```bash
# 1. Create Solution
dotnet new sln -n EduTrack

# 2. Create Projects
# Domain Layer (Class Library)
dotnet new classlib -n EduTrack.Domain

# Application Layer (Class Library)
dotnet new classlib -n EduTrack.Application

# Infrastructure Layer (Class Library)
dotnet new classlib -n EduTrack.Infrastructure

# Presentation Layers
dotnet new webapi -n EduTrack.Api
dotnet new mvc -n EduTrack.Web

# Frontend (React + Vite)
npm create vite@latest EduTrack.Frontend -- --template react
# (Then follow prompts: Select React, Select JavaScript/TypeScript)

# 3. Add Projects to Solution
dotnet sln add EduTrack.Domain
dotnet sln add EduTrack.Application
dotnet sln add EduTrack.Infrastructure
dotnet sln add EduTrack.Api
dotnet sln add EduTrack.Web

# 4. Add Project References (Dependencies)
# Application depends on Domain
dotnet add EduTrack.Application reference EduTrack.Domain

# Infrastructure depends on Application & Domain
dotnet add EduTrack.Infrastructure reference EduTrack.Application
dotnet add EduTrack.Infrastructure reference EduTrack.Domain

# Web and Api depend on Application & Infrastructure
dotnet add EduTrack.Web reference EduTrack.Application
dotnet add EduTrack.Web reference EduTrack.Infrastructure

dotnet add EduTrack.Api reference EduTrack.Application
dotnet add EduTrack.Api reference EduTrack.Infrastructure
```
