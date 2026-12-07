# 🚗 Locadora de Carros — Sistema de Gestão e Locações

Aplicativo multiplataforma desenvolvido em **C# com .NET MAUI** para o gerenciamento de uma locadora de veículos, aplicando a arquitetura **MVVM (Model-View-ViewModel)**, o padrão de projeto **Singleton** para controle global de sessão e persistência local com **SQLite**.

O sistema conta com controle de acesso baseado em perfis (**Administrador** e **Cliente**), permitindo a gestão completa da frota de veículos e o registro histórico de locações.

---

## ✨ Funcionalidades por Perfil

### 🔐 Autenticação e Cadastro
- **Login:** Validação de credenciais (`Email` e `Senha`) diretamente no banco de dados SQLite, armazenando a sessão ativa na classe Singleton `UsuarioAtual` e redirecionando automaticamente conforme o perfil.
- **Registro de Usuários:** Cadastro completo com validação de campos obrigatórios (`Nome`, `CPF`, `Email`, `Senha` e `Tipo de Usuário`).

### 🛠️ Painel do Administrador
- **Gestão da Frota (CRUD Completo):** Cadastro, edição, listagem e exclusão de veículos no banco SQLite.
- **Controle Global de Locações:** Visualização detalhada de todo o histórico de locações realizadas pelos clientes, exibindo o usuário, o veículo selecionado, data e hora.

### 🚘 Painel do Cliente
- **Catálogo de Veículos:** Visualização da frota cadastrada pelo administrador em tempo real (modo somente leitura).
- **Locação com Confirmação:** Seleção e reserva de veículos mediante confirmação do usuário, gravando o vínculo e o carimbo de data/hora (`dataHora`) no SQLite.
- **Meu Histórico:** Consulta de todas as locações realizadas pelo próprio usuário logado com seus respectivos horários.

---

## 🏗️ Arquitetura e Estrutura do Projeto

O projeto segue rigorosamente a separação de responsabilidades do padrão **MVVM**:

- **ViewModels:**
  - `UsuarioViewModel`: Responsável pelo cadastro, atualização, validação de login e integração com o estado global do usuário.
  - `ItemViewModel`: Gerencia as operações de CRUD dos veículos e a gravação/consulta do histórico de locações.
- **Padrão Singleton (`UsuarioAtual`):** Mantém em memória os dados do usuário autenticado (nome, e-mail e perfil) acessíveis globalmente em todas as telas da aplicação.
- **Banco de Dados (`SQLite`):**
  - `Usuario`: `id`, `nome`, `cpf`, `email`, `senha`, `tipo`
  - `Item` (Veículo): `id`, `nome`, `descricao`, `status`
  - `Historico`: `id`, `usuarioId`, `itemId`, `dataHora`

---

## 🛠️ Tecnologias Utilizadas

- **Linguagem:** C#
- **Framework:** .NET MAUI
- **Banco de Dados:** SQLite
- **Padrões de Projeto:** MVVM e Singleton
- **IDE:** Visual Studio

---

## 🚀 Como Executar o Projeto

1. Clone este repositório:
   ```bash
   git clone [https://github.com/LuanaGpo/AppLocadora.git](https://github.com/LuanaGpo/AppLocadora.git)
