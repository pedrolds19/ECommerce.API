# E-Commerce Simplificado

Um projeto de **e-commerce simplificado** desenvolvido em **C#** e **.NET 8**, com **Entity Framework Core**, JWT para autenticação e Swagger para testes.  
O projeto permite cadastro de clientes, login, CRUD de produtos (admin), carrinho de compras e finalização de pedidos.

---

## Tecnologias utilizadas

- .NET 8 (ASP.NET Core Web API)
- C#
- Entity Framework Core
- SQL Server / LocalDB
- JWT (JSON Web Tokens) para autenticação
- Swagger (OpenAPI) para documentação e testes
- Postman (opcional) para teste de endpoints

---

## Funcionalidades

### Cliente

- Cadastro e login de usuário
- Listar produtos disponíveis
- Adicionar itens ao carrinho
- Remover itens do carrinho
- Finalizar pedido / checkout
- Visualizar histórico de pedidos

### Admin

- CRUD de produtos
- Visualizar todos os pedidos
- Atualizar status de pedidos (Pendente, Pago, Enviado, Concluído)

---

## Instalação

1. Clone o repositório:

```bash
git clone https://github.com/pedrolds19/ECommerce.API
cd ECommerceSimplificado
```

2. Configure a connection string no appsettings.json:
```
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

3. Execute as migrations para criar o banco de dados:
```   
dotnet ef database update
```

4. Execute a aplicação:
```
   dotnet run
```
---

## Endpoints principais

### Autenticação
| Método | Endpoint             | Acesso  | Descrição                      | Exemplo (JSON)                                                                |
| ------ | -------------------- | ------- | ------------------------------ | ---------------------------------------------------------------------------------- |
| POST   | `/api/auth/register` | Público | Registrar cliente              | `{ "nomecompleto": "João Silva", "email": "joao@email.com", "senha": "Teste@123" }` |
| POST   | `/api/auth/login`    | Público | Login de usuário (retorna JWT) | `{ "email": "joao@email.com", "senha": "Teste@123" }`                           |

### Produtos
| Método | Endpoint             | Acesso        | Descrição                   | Exemplo (JSON)                                                                       |
| ------ | -------------------- | ------------- | --------------------------- | ----------------------------------------------------------------------------------------- |
| GET    | `/api/produtos`      | Cliente/Admin | Listar produtos disponíveis | –                                                                                         |
| POST   | `/api/produtos`      | Admin         | Criar produto               | `{ "nome": "Notebook Dell", "descricao": "i5, 8GB RAM, 256GB SSD", "preco": 3500.00 }`  |
| PUT    | `/api/produtos/{id}` | Admin         | Atualizar produto           | `{ "nome": "Notebook Dell", "descricao": "i7, 16GB RAM, 512GB SSD", "preco": 4500.00 }` |
| DELETE | `/api/produtos/{id}` | Admin         | Remover produto             | –                                                                                         |

### Carrinho (Cliente)

| Método | Endpoint                                      | Acesso  | Descrição                  | Exemplo (JSON) |
| ------ | --------------------------------------------- | ------- | -------------------------- | ------------------- |
| POST   | `/api/carrinho/add?productId={id}&quantity={qtd}` | Cliente | Adicionar item ao carrinho | –                   |
| GET    | `/api/carrinho`                                   | Cliente | Listar itens no carrinho   | –                   |
| DELETE | `/api/carrinho/remove/{itemId}`                   | Cliente | Remover item do carrinho   | –                   |
| DELETE | `/api/carrinho/clear`                             | Cliente | Limpar carrinho            | –                   |

### Pedidos

| Método | Endpoint                             | Acesso  | Descrição                  | Exemplo (JSON)                                                    |
| ------ | ------------------------------------ | ------- | -------------------------- | ---------------------------------------------------------------------- |
| POST   | `/api/pedidos/fazer-pedido`          | Cliente | Finalizar pedido           | –                                                                      |
| GET    | `/api/pedidos/meus-pedidos`            | Cliente | Histórico de pedidos       | –                                                                      |
| GET    | `/api/admin/pedidos`                  | Admin   | Listar todos os pedidos    | –                                                                      |
| GET    | `/api/admin/pedidos/{id}`        | Admin   | Detalhes de um pedido      | –                                                                      |
| PUT    | `/api/admin/pedidos/{id}/status` | Admin   | Atualizar status do pedido | `"Pago"` (valores: `"Pendente"`, `"Pago"`, `"Enviado"`, `"Concluído"`) |


## Autor
Desenvolvido por Pedro Ferreira

pedrofls19@gmail.com

Projeto com fins de estudo e portfólio profissional.
