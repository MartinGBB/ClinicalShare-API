# ClinicalShare - Backend API ⚙️

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white)
![.Net](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-316192?style=for-the-badge&logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-black?style=for-the-badge&logo=JSON%20web%20tokens)

Este repositório contém o core do sistema **ClinicalShare**, responsável pela gestão de identidades, persistência de dados clínicos e a lógica de segurança para acesso de emergência.

O objetivo principal é fornecer a trabalhadores e indivíduos uma forma rápida e segura de disponibilizar informações médicas críticas (como tipo sanguíneo, alergias e contatos de emergência) em situações de urgência.

Através da API, o usuário gerencia seu perfil clínico e gera uma URL dinâmica que pode ser convertida num QR Code. Este código pode ser afixado em crachás, capacetes ou equipamentos de proteção. Em caso de necessidade, um socorrista pode escanear o código e visualizar dados, mediante a inserção de um PIN de segurança definido pelo usuário, acessar a ficha médica completa incluindo o contato de emergência.

## 🏛️ Arquitetura e Design de Software

O projeto foi construído seguindo os princípios da **Clean Architecture** e **Domain-Driven Design (DDD)**, garantindo a separação de preocupações e a independência de frameworks.

### Camadas do Sistema:

1.  **Domain**: O coração do negócio. Contém as Entidades (`User`, `ClinicalProfile`, `EmergencyAccess`), Enums e Interfaces de Repositório. É uma camada pura, sem dependências externas.
2.  **Application**: Implementa os Casos de Uso (`UseCases`). Orquestra o fluxo de dados entre o domínio e as abstrações de infraestrutura.
3.  **Infrastructure**: Implementa a persistência com **Entity Framework Core**, integração com **PostgreSQL**, além de serviços de criptografia (BCrypt) e geração de Tokens (JWT).
4.  **Api**: Camada de entrada com Controllers REST, configuração de Injeção de Dependência.

    ![Arquitetura ClinicalShare](./public/architecture_diagram.png)

---

## 🛠️ Stack Tecnológica

- **Linguagem:** C# 12
- **Framework:** .NET 8
- **Banco de Dados:** PostgreSQL
- **ORM:** Entity Framework Core
- **Segurança:** JWT e BCrypt para hashing de senhas
- **Documentação:** Swagger (OpenAPI) com suporte a Bearer Token
- **Containerização:** Docker e Docker Compose

---

## 📂 Estrutura de Pastas

```text
src/
    ClinicalShare.Api            # Controllers e Configurações de inicialização
    ClinicalShare.Application    # DTOs, Use Cases e Mapeamentos
    ClinicalShare.Domain         # Entidades, Enums, Interfaces e Regras de Negócio
    ClinicalShare.Infrastructure # Contexto do Banco, Repositórios e Serviços Externos
```
---

## 🔐 Segurança e Acesso de Emergência

O sistema utiliza um modelo de segurança em duas etapas para dados sensíveis:

1.  **Acesso Público Limitado:** O QR Code (AccessGuid) fornece apenas o nome do usuário.
2.  **Acesso Protegido por PIN:** Para visualizar a ficha médica completa (alergias, doenças, etc.), é necessário validar um PIN de 4 dígitos definido pelo usuário.
3.  **Rotação de Acesso:** O usuário pode rotacionar seu QR Code a qualquer momento, invalidando o código anterior para maior segurança.

---

## 📍 Principais Endpoints

A API está organizada em módulos de domínio. Para ver a lista completa, parâmetros e testar as requisições, utilize o **Swagger UI**.
![Swagger ClinicalShare](./public/swagger_doc.png)

---

## 🚀 Como Executar o Projeto

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Passo a Passo

1.  **Clonar o Repositório:**

    ```bash
    git clone https://github.com/MartinGBB/ClinicalShare-API.git
    cd ClinicalShare-API
    ```

2.  **Configurar Variáveis de Ambiente:**
    Crie um arquivo `.env` na raiz do projeto (use o `.env.example` como base):

    ```env
    DB_PASSWORD=sua_senha_db
    JWT_SECRET=seu_segredo_jwt_longo_e_seguro
    ```

3.  **Executar via Docker Compose:**

    ```bash
    docker-compose up -d
    ```

    Este comando subirá o banco de dados PostgreSQL e a API automaticamente.

4.  **Acessar a Documentação:**
    A API estará disponível em `http://localhost:8080` (Docker) ou `http://localhost:5101` (Local).
    Acesse o Swagger em: `/swagger/index.html`.

---

## 🔗 Integração

Este serviço é consumido pelo frontend: [ClinicalShare-Web](https://github.com/MartinGBB/ClinicalShare-Web.git)

---

<a><img src="https://github.com/MartinGBB.png" width="100px;" alt="Avatar"/></a>

Desenvolvido por Martin G Brazón 🚀

[![LinkedIn](https://img.shields.io/badge/linkedin-%230077B5.svg?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/martinbrazon/)
[![Gmail](https://img.shields.io/badge/Gmail-D14836?style=for-the-badge&logo=gmail&logoColor=white)](mailto:martingbrazon@gmail.com)

---

📝 Licença
Este projeto está sob a licença MIT. Consulte o arquivo [LICENSE](https://github.com/MartinGBB/ClinicalShare-Api/blob/main/LICENSE) para mais detalhes.

---

### 🎓 Contexto Acadêmico
Este projeto foi desenvolvido originalmente como parte da formação da **PUCRS**. Embora tenha nascido em ambiente acadêmico, foi projetado sob padrões rigorosos de engenharia de software para simular um ambiente de produção real.

