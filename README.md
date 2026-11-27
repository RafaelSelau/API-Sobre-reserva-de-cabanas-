# API de Reserva de Cabanas

Sistema de gerenciamento de cabanas para hospedagem, com backend em ASP.NET Core (.NET 10), persistência via Entity Framework Core + SQLite e frontend integrado servido pela mesma origem da API.

---

## Vídeo de demonstração — AS

> 🎥 **Link do vídeo:** *(inserir aqui após a gravação)*

---

## Vídeo de demonstração — AP2

[🎥 Assistir ao vídeo da AP2](https://drive.google.com/drive/folders/1O5giF3Bto_Sd7zcZuD-uClVs-diZ9C6Q?usp=drive_link)

---

## Vídeo da apresentação — AP1

[🎥 Assistir ao vídeo da AP1](https://drive.google.com/file/d/1-XAqPWscxndzbCum5kGNHDnvuLQJIa49/view?usp=sharing)

---

## Objetivo do Projeto

API REST para cadastro, listagem, edição e exclusão de cabanas disponíveis para hospedagem. O projeto evoluiu da AP1 (lista em memória) para a AP2 (persistência real com SQLite via Entity Framework Core), com frontend integrado e, agora na AS, com organização de código por responsabilidade (Models, Dtos, Data).

---

## Tecnologias Utilizadas

| Tecnologia                        | Finalidade                             |
|-----------------------------------|----------------------------------------|
| C# / .NET 10                      | Linguagem e plataforma                 |
| ASP.NET Core — Minimal API        | Backend e roteamento HTTP              |
| Entity Framework Core 9           | ORM e acesso ao banco de dados         |
| SQLite                            | Banco de dados relacional local        |
| HTML + CSS + JavaScript (Vanilla) | Interface web (frontend)               |
| Bruno / Postman                   | Testes de API                          |

---

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- `dotnet-ef` (ferramenta global — veja instruções abaixo)
- Git

---

## Estrutura de Pastas

```
API Sobre reserva de cabanas/
├── Models/
│   └── Cabana.cs             # Entidade principal (Id, Nome, Localizacao, PrecoPorNoite, CapacidadeHospedes, Disponivel)
├── Dtos/
│   └── CabanaInputDto.cs     # DTO de entrada para POST e PUT (sem o Id)
├── Data/
│   └── AppDbContext.cs       # DbContext do EF Core — mapeamento da tabela Cabanas
├── Migrations/               # Migrations geradas automaticamente pelo EF Core
├── wwwroot/
│   └── index.html            # Frontend integrado (HTML + CSS + JS)
├── Properties/
│   └── launchSettings.json   # Porta 5050
├── bruno/                    # Collection do Bruno (00 a 07)
│   ├── environments/
│   │   └── Local.bru         # Ambiente local (baseUrl = http://localhost:5050)
│   └── *.bru                 # Requisições individuais
├── Collection/
│   └── ApiCabanas.postman_collection.json
├── Program.cs                # Inicialização, registro do EF Core, middleware e todos os endpoints
├── ApiCabanas.csproj         # Definição do projeto e pacotes NuGet
├── appsettings.json          # Connection string do SQLite
├── .gitignore
└── README.md
```

### Responsabilidades de cada camada

| Arquivo/Pasta         | Responsabilidade                                                                    |
|-----------------------|-------------------------------------------------------------------------------------|
| `Models/Cabana.cs`    | Define a entidade `Cabana` com suas propriedades. É a representação da tabela no banco. |
| `Dtos/CabanaInputDto.cs` | DTO de entrada para criação e atualização. Não inclui o `Id` (gerado pelo banco). |
| `Data/AppDbContext.cs` | Configura o DbContext do Entity Framework Core, mapeia `Cabanas` e define restrições. |
| `Migrations/`         | Versionamento do schema do banco. Permite recriar o banco do zero com `dotnet ef database update`. |
| `Program.cs`          | Ponto de entrada da aplicação: registra serviços, configura middleware, aplica migrations e define todos os endpoints do CRUD. |
| `wwwroot/index.html`  | Interface web servida estaticamente pela mesma origem da API. |

---

## Instalação e Execução

### 1. Clonar o repositório

```bash
git clone https://github.com/RafaelSelau/API-Sobre-reserva-de-cabanas-.git
cd "API-Sobre-reserva-de-cabanas-"
```

### 2. Restaurar os pacotes

```bash
dotnet restore
```

### 3. Instalar a ferramenta EF Core (se ainda não instalada)

```bash
dotnet tool install --global dotnet-ef
```

### 4. Preparar o banco de dados SQLite

O banco é criado **automaticamente** ao iniciar a aplicação (`db.Database.Migrate()` em `Program.cs`).

Caso queira criar manualmente antes de executar:

```bash
dotnet ef database update
```

> O arquivo `cabanas.db` será criado na raiz do projeto com a tabela `Cabanas` pronta.
> O banco **não é versionado** (está no `.gitignore`), mas as **Migrations estão versionadas** em `Migrations/`.

### 5. Executar a aplicação

```bash
dotnet run
```

### 6. Acessar

- **Frontend (interface web):** http://localhost:5050
- **API REST:** http://localhost:5050/api/cabanas

---

## Endpoints da API

| Método   | Rota                | Descrição                        | Código HTTP     |
|----------|---------------------|----------------------------------|-----------------|
| `GET`    | `/`                 | Verifica se a API está no ar     | 200 OK          |
| `GET`    | `/api/cabanas`      | Lista todas as cabanas           | 200 OK          |
| `GET`    | `/api/cabanas/{id}` | Busca uma cabana por ID          | 200 OK / 404    |
| `POST`   | `/api/cabanas`      | Cadastra uma nova cabana         | 201 Created     |
| `PUT`    | `/api/cabanas/{id}` | Atualiza uma cabana existente    | 200 OK / 404    |
| `DELETE` | `/api/cabanas/{id}` | Remove uma cabana                | 204 No Content / 404 |

---

## Exemplos de JSON

### POST — Cadastrar cabana

```http
POST http://localhost:5050/api/cabanas
Content-Type: application/json
```

```json
{
  "nome": "Cabana Vista da Serra",
  "localizacao": "Campos do Jordão, SP",
  "precoPorNoite": 450.00,
  "capacidadeHospedes": 4,
  "disponivel": true
}
```

**Resposta `201 Created`:**

```json
{
  "id": 1,
  "nome": "Cabana Vista da Serra",
  "localizacao": "Campos do Jordão, SP",
  "precoPorNoite": 450.00,
  "capacidadeHospedes": 4,
  "disponivel": true
}
```

---

### GET — Listar todas

```http
GET http://localhost:5050/api/cabanas
```

Retorna `200 OK` com array de cabanas.

---

### GET por ID

```http
GET http://localhost:5050/api/cabanas/1
```

Retorna `200 OK` ou `404 Not Found` com `{ "mensagem": "Cabana com ID 1 não encontrada." }`.

---

### PUT — Atualizar

```http
PUT http://localhost:5050/api/cabanas/1
Content-Type: application/json
```

```json
{
  "nome": "Cabana Vista da Serra Premium",
  "localizacao": "Campos do Jordão, SP",
  "precoPorNoite": 600.00,
  "capacidadeHospedes": 6,
  "disponivel": true
}
```

Retorna `200 OK` com os dados atualizados ou `404 Not Found`.

---

### DELETE — Remover

```http
DELETE http://localhost:5050/api/cabanas/1
```

Retorna `204 No Content` ou `404 Not Found`.

---

## Testes — Collection do Bruno

A pasta `bruno/` contém a collection completa com 8 requisições prontas:

| #  | Arquivo                                  | Método   | Rota                        |
|----|------------------------------------------|----------|-----------------------------|
| 00 | `00 - API no ar.bru`                     | GET      | `/`                         |
| 01 | `01 - Listar.bru`                        | GET      | `/api/cabanas`              |
| 02 | `02 - Buscar por id.bru`                 | GET      | `/api/cabanas/1`            |
| 03 | `03 - Cadastrar.bru`                     | POST     | `/api/cabanas`              |
| 04 | `04 - Atualizar.bru`                     | PUT      | `/api/cabanas/3`            |
| 05 | `05 - Remover.bru`                       | DELETE   | `/api/cabanas/3`            |
| 06 | `06 - Confirmar remocao.bru`             | GET      | `/api/cabanas/3` (→ 404)    |
| 07 | `07 - Segunda Cabana (Persistencia).bru` | POST     | `/api/cabanas`              |

### Como executar no Bruno (interface gráfica)

1. Abra o **Bruno**
2. Clique em **Open Collection** e selecione a pasta `bruno/` deste projeto
3. Ative o ambiente **Local** (já configurado com `baseUrl = http://localhost:5050`)
4. Execute as requisições na ordem de 00 a 07
5. Anote o `id` retornado pelo 07 para o teste de persistência

### Como executar via CLI do Bruno

```bash
# Instalar o Bruno CLI (se ainda não instalado)
npm install -g @usebruno/cli

# Executar toda a collection com o ambiente Local
cd "API Sobre reserva de cabanas"
bru run bruno/ --env Local
```

---

## Teste de Persistência

Para demonstrar que os dados persistem após reiniciar a API:

1. Com a API rodando, execute a requisição `07 - Segunda Cabana (Persistencia)` no Bruno
2. Anote o `id` retornado (ex: `2`)
3. Pare a API com `Ctrl+C`
4. Reinicie com `dotnet run`
5. Execute `GET /api/cabanas/{id}` com o ID anotado
6. Os dados estarão disponíveis — confirmando persistência via SQLite

---

## Persistência dos Dados

- Os dados são armazenados no arquivo **`cabanas.db`** (SQLite) na raiz do projeto.
- O banco é criado automaticamente na inicialização (`db.Database.Migrate()`).
- Os registros **persistem entre reinicializações** da aplicação.
- O arquivo `cabanas.db` está no `.gitignore` e **não é versionado**.
- As **Migrations** estão versionadas em `Migrations/` e permitem recriar o banco com `dotnet ef database update`.

---

## Comandos Úteis

```bash
# Restaurar pacotes
dotnet restore

# Compilar
dotnet build

# Criar banco de dados (via migrations)
dotnet ef database update

# Executar a aplicação
dotnet run

# Adicionar nova migration (somente se alterar o Model)
dotnet ef migrations add NomeDaMigration

# Executar testes Bruno via CLI
bru run bruno/ --env Local
```

---

## Vídeo de demonstração — AS

### Roteiro sugerido para gravação

1. **Repositório GitHub:** Mostre que é o mesmo repositório da AP1/AP2, agora com o commit da AS.
2. **Estrutura:** Mostre as pastas `Models/`, `Dtos/`, `Data/`, `Migrations/`, `wwwroot/`, `bruno/`.
3. **Código:** Explique brevemente cada camada:
   - `Cabana.cs` → entidade
   - `CabanaInputDto.cs` → DTO de entrada
   - `AppDbContext.cs` → DbContext
   - `Program.cs` → endpoints e configurações
4. **Iniciar API:** Execute `dotnet run` no terminal. Mostre a porta 5050 e que o banco foi aplicado.
5. **Bruno — CRUD completo:**
   - `00` → GET `/` → 200 OK
   - `01` → GET `/api/cabanas` → 200 OK (lista)
   - `03` → POST → 201 Created (anote o ID)
   - `02` → GET `/api/cabanas/{id}` → 200 OK
   - `04` → PUT → 200 OK
   - `05` → DELETE → 204 No Content
   - `06` → GET → 404 Not Found
   - `07` → POST segunda cabana → 201 Created (anote o ID)
6. **Persistência:**
   - Pare a API com `Ctrl+C`
   - Reinicie com `dotnet run`
   - Execute GET com o ID da segunda cabana → 200 OK com os dados
7. **Frontend:** Acesse `http://localhost:5050` e demonstre cadastro/listagem/edição/exclusão pela interface.
8. **Encerrar:** Revise o repositório GitHub no navegador, mostrando os commits e o README atualizado.

> 🎥 Após gravar, insira o link público aqui na seção "Vídeo de demonstração — AS".
