# 🍪 CHED ERP

Sistema de gestão de receitas e custos desenvolvido em **C# e .NET**, criado a partir de uma necessidade real vivenciada durante a administração de um pequeno negócio de confeitaria.

![C#](https://img.shields.io/badge/C%23-Programming-512BD4?logo=csharp)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)
![Status](https://img.shields.io/badge/Status-Em%20desenvolvimento-yellow)

---

## 📖 Sobre o projeto

O **CHED ERP** nasceu a partir de uma dificuldade que enfrentei ao administrar um pequeno negócio de confeitaria.

No início, controlar manualmente os **custos das receitas, alterações nos preços dos ingredientes e o impacto dessas mudanças no custo final dos produtos** era uma tarefa trabalhosa.

A partir dessa experiência surgiu a ideia de desenvolver uma solução própria para organizar essas informações e, ao mesmo tempo, aplicar na prática os conhecimentos adquiridos durante meus estudos em desenvolvimento de software.

O projeto está sendo desenvolvido em **C# e .NET** e evolui conforme avanço nos meus estudos e identifico novas necessidades para o sistema.

---

## ⚙️ Funcionalidades

Atualmente, o sistema permite:

- 📦 Cadastrar ingredientes
- 🔎 Consultar ingredientes cadastrados
- 🗑️ Excluir ingredientes
- 🍰 Criar receitas
- ➕ Adicionar ingredientes às receitas
- ➖ Remover ingredientes das receitas
- ✏️ Alterar o rendimento de uma receita
- 🗑️ Excluir receitas
- 💰 Calcular o custo total de uma receita
- 🧮 Calcular o custo por unidade produzida
- 💾 Salvar ingredientes e receitas localmente em arquivos JSON
- 🔄 Carregar automaticamente os dados salvos ao iniciar o sistema

---

## 🧠 Conceitos aplicados

Durante o desenvolvimento do CHED ERP, venho aplicando conceitos como:

- Programação Orientada a Objetos (POO)
- Classes e objetos
- Encapsulamento
- Construtores
- Propriedades
- Coleções `List<T>`
- Composição entre objetos
- Métodos
- Estruturas de repetição e decisão
- Validação de entradas
- Manipulação de arquivos
- Serialização e desserialização JSON
- Separação de entidades
- Lógica de negócios

---

## 🛠️ Tecnologias

- **C#**
- **.NET 9**
- **System.Text.Json**
- **Git**
- **GitHub**
- **Visual Studio**

---

## 🏗️ Estrutura atual

```text
CHED ERP
│
├── Entities/
│   ├── Ingredientes.cs
│   ├── ItemReceita.cs
│   ├── Receita.cs
│   └── UnidadeMedida.cs
│
├── Program.cs
├── ChedERP.csproj
└── ChedERP.sln
```

As entidades representam os principais elementos do domínio da aplicação.

`Ingrediente` armazena informações como nome, preço e quantidade do pacote, além de calcular o custo unitário do ingrediente.

`ItemReceita` relaciona um ingrediente à quantidade utilizada em determinada receita.

`Receita` mantém seus ingredientes e contém a lógica responsável pelo cálculo do custo total da produção.

---

## 💻 Executando o projeto

### Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Git

Clone o repositório:

```bash
git clone https://github.com/GustavoMS1/ched-erp.git
```

Acesse a pasta:

```bash
cd ched-erp
```

Execute:

```bash
dotnet run
```

---

## 🗺️ Roadmap

O CHED ERP ainda está em desenvolvimento.

Algumas evoluções planejadas:

- [ ] Melhorar a organização e arquitetura do código
- [ ] Implementar edição completa de ingredientes
- [ ] Melhorar as validações
- [ ] Criar controle de estoque
- [ ] Criar histórico de alterações de preços
- [ ] Implementar banco de dados
- [ ] Evoluir o projeto para uma API REST
- [ ] Implementar testes automatizados
- [ ] Criar uma interface para o sistema

> O roadmap poderá mudar conforme o projeto evolui e novos conhecimentos são incorporados.

---

## 🎯 Objetivo do projeto

Além de solucionar uma necessidade que surgiu de uma experiência real, o CHED ERP faz parte do meu processo de aprendizado e evolução como desenvolvedor **Backend .NET**.

O objetivo é evoluir gradualmente o sistema conforme avanço em C#, .NET, banco de dados, APIs e boas práticas de desenvolvimento.

---

## 👨‍💻 Autor

**Gustavo Santos**

Estudante de Análise e Desenvolvimento de Sistemas, com foco em desenvolvimento Backend utilizando C# e .NET.

[LinkedIn](https://www.linkedin.com/in/gustavomms/) • [GitHub](https://github.com/GustavoMS1)
