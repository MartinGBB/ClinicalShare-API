# ClinicalShare - Backend API ⚙️
Este repositório contém o "core" do sistema **ClinicalShare**, responsável pela gestão de identidades, persistência de dados clínicos e a lógica de segurança para acesso de emergência.

A ideia deste projeto é fornecer uma forma fácil do trabalhador cadastrar essas informações e gerar um código QR com o link para visualizar seu cadastro público. Esse código QR pode ser impresso e colado na parte traseira de seu crachá ou outro equipamento que julgar interessante.

## 🚀 Tecnologias e Arquitetura
- **Framework:** .NET 8 (C#).
- **Padrão:** Clean Architecture + DDD (Domain-Driven Design).
- **ORM:** Entity Framework Core.
- **Database:** PostgreSQL.

## 🛠️ Modelagem de Dados
A API gerencia três domínios isolados para garantir a segurança:
1. **Identity (`users`)**: Autenticação e credenciais.
2. **Domain (`clinical_profiles`)**: Dados sensíveis de saúde.
3. **Security (`emergency_access`)**: Tokens GUID e PINs de acesso.

## ⚙️ Como Executar (Preview)

> **Nota:** O projeto encontra-se atualmente na **Fase 1 (Planejamento)**. As instruções de execução serão atualizadas conforme o avanço das Sprints de desenvolvimento.

1.  **Clonar o repositório:**
    ```bash
    git clone [https://github.com/MartinGBB/ClinicalShare-API.git](https://github.com/MartinGBB/ClinicalShare-API.git)
    ```
2.  **Backend:** Acessar a pasta `/` e executar `dotnet run`.

## 🔗 Integração
Este serviço é consumido pelo frontend: [ClinicalShare-Web](https://github.com/MartinGBB/ClinicalShare-Web.git)
