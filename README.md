# CLYVO VET API

## Descrição do Projeto

A **CLYVO VET API** é uma API RESTful desenvolvida em ASP.NET Core para gerenciamento inteligente da jornada de saúde animal.

O projeto permite o controle de:

* Tutores
* Pets
* Clínicas veterinárias
* Consultas
* Vacinas
* Medicamentos
* Alertas automáticos

A aplicação utiliza:

* ASP.NET Core Web API
* Entity Framework Core
* Oracle Database
* OpenAPI/Swagger
* Scalar API Reference

O objetivo da plataforma é transformar o cuidado veterinário em um modelo contínuo, preventivo e integrado.

---

# Tecnologias Utilizadas

* .NET 10
* ASP.NET Core
* Entity Framework Core
* Oracle Entity Framework Core
* OpenAPI
* Scalar.AspNetCore

---

# Estrutura do Projeto

```bash
ClyvoVet/
 ├── Controllers/
 ├── Data/
 ├── DTOs/
 ├── Models/
 ├── Services/
 ├── Program.cs
 ├── appsettings.json
 └── ClyvoVet.csproj
```

---

# Configuração do Banco Oracle

Configure a connection string no arquivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "OracleConnection": "User Id=USUARIO;Password=SENHA;Data Source=HOST:PORTA/SERVICE_NAME"
  }
}
```

Exemplo:

```json
{
  "ConnectionStrings": {
    "OracleConnection": "User Id=system;Password=123456;Data Source=localhost:1521/XEPDB1"
  }
}
```

---

# Instalação e Execução

## 1. Clonar o repositório

```bash
git clone https://github.com/Matheus-Almeida-Ribeiro/ClyvoVet-API
```

---

## 2. Acessar a pasta do projeto

```bash
cd ClyvoVet
```

---

## 3. Restaurar dependências

```bash
dotnet restore
```

---

## 4. Executar a aplicação

```bash
dotnet run
```

A API será iniciada em:

```bash
https://localhost:7191/scalar/v1
```

---

# Documentação da API

## OpenAPI JSON

```bash
/openapi/v1.json
```

## Scalar API Reference

```bash
/scalar/v1
```

---

# Rotas da API

## Tutores

| Método | Rota                     | Descrição              |
| ------ | ------------------------ | ---------------------- |
| GET    | `/api/tutores`           | Lista todos os tutores |
| GET    | `/api/tutores/{id}`      | Busca tutor por ID     |
| GET    | `/api/tutores/{id}/pets` | Lista pets do tutor    |
| POST   | `/api/tutores`           | Cria um tutor          |
| PUT    | `/api/tutores/{id}`      | Atualiza um tutor      |
| DELETE | `/api/tutores/{id}`      | Remove um tutor        |

---

## Pets

| Método | Rota             | Descrição           |
| ------ | ---------------- | ------------------- |
| GET    | `/api/pets`      | Lista todos os pets |
| GET    | `/api/pets/{id}` | Busca pet por ID    |
| POST   | `/api/pets`      | Cria um pet         |
| PUT    | `/api/pets/{id}` | Atualiza um pet     |
| DELETE | `/api/pets/{id}` | Remove um pet       |

---

## Clínicas

| Método | Rota                 | Descrição            |
| ------ | -------------------- | -------------------- |
| GET    | `/api/clinicas`      | Lista clínicas       |
| GET    | `/api/clinicas/{id}` | Busca clínica por ID |
| POST   | `/api/clinicas`      | Cria clínica         |
| PUT    | `/api/clinicas/{id}` | Atualiza clínica     |
| DELETE | `/api/clinicas/{id}` | Remove clínica       |

---

## Consultas

| Método | Rota                  | Descrição             |
| ------ | --------------------- | --------------------- |
| GET    | `/api/consultas`      | Lista consultas       |
| GET    | `/api/consultas/{id}` | Busca consulta por ID |
| POST   | `/api/consultas`      | Cria consulta         |
| PUT    | `/api/consultas/{id}` | Atualiza consulta     |
| DELETE | `/api/consultas/{id}` | Remove consulta       |

---

## Vacinas

| Método | Rota                | Descrição           |
| ------ | ------------------- | ------------------- |
| GET    | `/api/vacinas`      | Lista vacinas       |
| GET    | `/api/vacinas/{id}` | Busca vacina por ID |
| POST   | `/api/vacinas`      | Cria vacina         |
| PUT    | `/api/vacinas/{id}` | Atualiza vacina     |
| DELETE | `/api/vacinas/{id}` | Remove vacina       |

---

## Medicamentos

| Método | Rota                     | Descrição                |
| ------ | ------------------------ | ------------------------ |
| GET    | `/api/medicamentos`      | Lista medicamentos       |
| GET    | `/api/medicamentos/{id}` | Busca medicamento por ID |
| POST   | `/api/medicamentos`      | Cria medicamento         |
| PUT    | `/api/medicamentos/{id}` | Atualiza medicamento     |
| DELETE | `/api/medicamentos/{id}` | Remove medicamento       |

---

## Alertas

| Método | Rota                            | Descrição              |
| ------ | ------------------------------- | ---------------------- |
| GET    | `/api/alertas`                  | Lista alertas          |
| GET    | `/api/alertas/{id}`             | Busca alerta por ID    |
| POST   | `/api/alertas/gerar-global`     | Gera alertas globais   |
| PATCH  | `/api/alertas/{id}/marcar-lido` | Marca alerta como lido |
| DELETE | `/api/alertas/{id}`             | Remove alerta          |

---

# Funcionalidades do Sistema

* Cadastro de tutores e pets
* Gerenciamento de vacinas
* Controle de consultas veterinárias
* Controle de medicamentos
* Sistema automático de alertas
* Avaliação de risco dos pets
* Integração com Oracle Database
* Documentação automática da API

---

# Autor

Projeto desenvolvido para o desafio técnico da plataforma CLYVO VET.
