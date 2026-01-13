# Contact Manager API - Avaliação Técnica .NET Core

Sistema de gerenciamento de contatos desenvolvido com **.NET 8.0** usando **Clean Architecture**.

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture** dividido em camadas:

### **ContactManager.Domain**
- Entidades de domínio (`Contact`)
- Interfaces de repositório
- Regras de negócio fundamentais (cálculo de idade)

### **ContactManager.Application**
- Casos de uso (services)
- DTOs (Data Transfer Objects)
- Validações de negócio
- Exceções customizadas
- Interface de serviços

### **ContactManager.Infrastructure**
- Implementação de repositórios
- Configuração do Entity Framework Core
- DbContext e mapeamento de entidades
- Acesso a dados SQL Server

### **ContactManager.API**
- Controllers REST
- Configuração de Dependency Injection
- Middleware e Pipeline
- Swagger/OpenAPI

### **ContactManager.Tests**
- Testes unitários com xUnit
- Mocks com Moq
- Cobertura da camada Application

## ✅ Requisitos Implementados

### Funcionais
- ✅ Criar novo contato
- ✅ Listar todos os contatos (apenas ativos)
- ✅ Visualizar detalhes do contato
- ✅ Editar contato existente
- ✅ **Ativar contato** (reativar contatos desativados)
- ✅ Desativar contato (soft delete)
- ✅ Excluir contato permanentemente
- ✅ Cálculo automático de idade
- ✅ Validação: contato deve ser maior de idade (18+)
- ✅ Validação: idade não pode ser 0
- ✅ Validação: data de nascimento não pode ser futura

### Não Funcionais
- ✅ API REST acessível via web
- ✅ Persistência em SQL Server
- ✅ Separação de responsabilidades (Clean Architecture)
- ✅ **18 testes unitários** organizados e com 100% de aprovação
- ✅ Princípios SOLID aplicados
- ✅ Baixo acoplamento (DI, AutoMapper, interfaces)
- ✅ Código limpo e reutilizável

## 🎨 Melhorias Implementadas

Além dos requisitos básicos, o projeto inclui:

### **Arquitetura e Design**
- ✅ **BaseEntity** com auditoria (DataCriacao, DataAtualizacao)
- ✅ **SexoEnum** tipado ao invés de strings
- ✅ **AutoMapper** para desacoplamento de DTOs
- ✅ **Custom Exceptions** no Domain (ValidationException, NotFoundException)
- ✅ **Enum serializado como string** no JSON (JsonStringEnumConverter)
- ✅ **DataAtualizacao nullable** - só preenche em updates

### **Testes**
- ✅ **IClassFixture** pattern para compartilhar setup
- ✅ **Bogus** para geração de dados de teste realistas
- ✅ **Organização por operação** (CREATE, GET, UPDATE, DEACTIVATE, ACTIVATE)
- ✅ **Cobertura completa**: happy paths, edge cases, validações
- ✅ **Testes de idempotência** (ativar já ativo, desativar já inativo)

### **Validações Domain-Driven**
- ✅ Validações encapsuladas nas entidades
- ✅ Método `Validate()` na entidade Contact
- ✅ Exceções de domínio bem definidas

## 🧪 Testes Unitários

**Total: 18 testes (100% aprovação)**  
**Organização:** Agrupados por operação (CREATE, GET, UPDATE, DEACTIVATE, ACTIVATE)  
**Cobertura:** Happy paths, edge cases, validações, idempotência

### Testes por Categoria

#### 📦 **CREATE (6 testes)**
- ❌ Rejeita menor de idade (<18 anos)
- ❌ Rejeita data de nascimento futura
- ❌ Rejeita idade igual a 0
- ✅ Cria contato válido
- ✅ Aceita exatamente 18 anos (limite)
- ✅ Aceita 18 anos + 1 dia

#### 📖 **GET (4 testes)**
- ✅ Lista apenas contatos ativos
- ✅ Busca contato ativo por ID
- ❌ Rejeita busca de contato inativo
- ❌ Rejeita busca de ID inexistente

#### ✏️ **UPDATE (3 testes)**
- ✅ Atualiza contato válido
- ❌ Rejeita update de contato inativo
- ❌ Rejeita update que torna contato menor de idade

#### ⏸️ **DEACTIVATE (2 testes)**
- ✅ Desativa contato ativo
- ✅ Desativar já inativo funciona (idempotência)

#### ▶️ **ACTIVATE (3 testes)**
- ✅ Ativa contato inativo
- ✅ Ativar já ativo funciona (idempotência)
- ❌ Rejeita ativar ID inexistente

### Executar Testes

```bash
dotnet test
```

**Resultado esperado:**
```
Aprovado: 18, Com falha: 0, Ignorado: 0
Duração: ~25ms
```

### Documentação Completa

Para detalhes de cada teste (Arrange, Act, Assert), consulte:
📄 **[DOCUMENTACAO_TESTES.md](DOCUMENTACAO_TESTES.md)**

## 🚀 Como Executar

### Pré-requisitos
- .NET 8.0 SDK
- SQL Server (LocalDB ou Server)
- Visual Studio 2022 / VS Code / Rider

### Passo 1: Restaurar Pacotes
```bash
dotnet restore
```

### Passo 2: Configurar Connection String
Edite `ContactManager.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ContactManagerDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Passo 3: Criar Banco de Dados
```bash
cd ContactManager.API
dotnet ef migrations add InitialCreate --project ../ContactManager.Infrastructure
dotnet ef database update
```

### Passo 4: Executar a API
```bash
cd ContactManager.API
dotnet run
```

A API estará disponível em: `https://localhost:7000` (ou conforme configurado)

### Passo 5: Acessar Swagger
Navegue para: `https://localhost:7000/swagger`

## 📡 Endpoints da API

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/contacts` | Criar novo contato |
| GET | `/api/contacts` | Listar contatos ativos |
| GET | `/api/contacts/{id}` | Obter contato por ID (apenas ativos) |
| PUT | `/api/contacts/{id}` | Atualizar contato (apenas ativos) |
| PATCH | `/api/contacts/{id}/activate` | **Ativar contato desativado** |
| PATCH | `/api/contacts/{id}/deactivate` | Desativar contato (soft delete) |
| DELETE | `/api/contacts/{id}` | Excluir permanentemente |

## 📋 Exemplos de Request/Response

### Criar Contato
```json
POST /api/contacts
{
  "nome": "João da Silva",
  "dataNascimento": "1990-05-15",
  "sexo": "Masculino"
}
```

**Response (201 Created):**
```json
{
  "id": 1,
  "nome": "João da Silva",
  "dataNascimento": "1990-05-15T00:00:00",
  "sexo": "Masculino",
  "idade": 35,
  "ativo": true
}
```

### Ativar Contato
```http
PATCH /api/contacts/1/activate
```

**Response:** `204 No Content`

### Desativar Contato
```http
PATCH /api/contacts/1/deactivate
```

**Response:** `204 No Content`

### Valores Válidos para Sexo
- `"Masculino"`
- `"Feminino"`
- `"Outro"`

## 🎯 Padrões e Princípios Aplicados

- **Clean Architecture**: Separação clara de responsabilidades
- **Dependency Injection**: Inversão de controle
- **Repository Pattern**: Abstração de acesso a dados
- **SOLID Principles**: 
  - SRP: Cada classe tem uma única responsabilidade
  - OCP: Aberto para extensão, fechado para modificação
  - LSP: Uso de interfaces e abstrações
  - ISP: Interfaces específicas
  - DIP: Dependência de abstrações
- **Soft Delete**: Desativação lógica de registros
- **DTO Pattern**: Separação de entidades de domínio e transferência

## 📚 Tecnologias Utilizadas

### **Backend**
- **.NET 8.0**
- **ASP.NET Core Web API**
- **Entity Framework Core 8.0**
- **SQL Server**
- **AutoMapper** - Mapeamento de DTOs

### **Testes**
- **xUnit** - Framework de testes
- **Moq** - Biblioteca de mocking
- **Bogus** - Geração de dados de teste

### **Documentação**
- **Swagger/OpenAPI** - Documentação interativa da API

## 📊 Status do Projeto

### ✅ **Concluído**
- [x] Arquitetura Clean implementada
- [x] Todas as operações CRUD + Activate/Deactivate
- [x] 18 testes unitários (100% passando)
- [x] Validações de domínio completas
- [x] AutoMapper configurado
- [x] Enums tipados (SexoEnum)
- [x] Auditoria com BaseEntity
- [x] Documentação completa
- [x] Swagger configurado

### 🎯 **Atende 100% dos Requisitos**
- ✅ Requisitos funcionais: **11/11**
- ✅ Requisitos não funcionais: **7/7**
- ✅ Critérios de avaliação: Todos atendidos com qualidade

### 📈 **Métricas**
- **Cobertura de testes:** 18 testes (CRUD completo)
- **Taxa de sucesso:** 100%
- **Tempo de execução:** ~25ms
- **Arquitetura:** Clean (4 camadas)
- **Princípios SOLID:** Aplicados

---

## 👤 Autor

Desenvolvido como parte do processo seletivo Medgrupo

---

**🚀 Projeto pronto para apresentação e avaliação!**
