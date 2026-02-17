# 🚀 Desafio QA — Blindando Seu Código com TDD e Testes Unitários (.NET Core)

Este projeto faz parte do Bootcamp de QA e foi desenvolvido como evolução do desafio proposto, com foco em:

*   Aplicação prática de **TDD (Test Driven Development)**
*   Cobertura de testes unitários com **xUnit**
*   Refatoração e Código Limpo (Clean Code)
*   Tratamento de exceções e regras de negócio
*   Histórico de operações com lógica de fila

Este repositório serve também como **guia prático de implementação de testes unitários em .NET 8**.

---

# 📚 Objetivo do Projeto

Construir e blindar uma **Calculadora funcional**, aplicando:

*   Ciclo Red-Green-Refactor
*   Validação de cenários de sucesso e falha
*   Uso de `[Theory]` e `[Fact]` do xUnit para otimização
*   Garantia de qualidade com cobertura de código acima de 80%

---

# 🧠 Stack Utilizada

*   .NET 8.0 (Core)
*   C#
*   xUnit
*   Coverlet (Cobertura de Código)
*   Visual Studio Code

---

# 🗂️ Estrutura Final do Projeto

```text
📁 Calculadora
│
├── 📁 Services
│   └── CalculadoraImp.cs  (Lógica de Negócio)
│
├── 📄 Program.cs          (Entry Point)
├── 📄 Calculadora.csproj
│
📁 Calculadora.Tests
│
├── 📁 Unit
│   └── CalculadoraTests.cs (Testes Unitários)
│
├── 📄 Usings.cs
├── 📄 Calculadora.Tests.csproj
│
📄 CalculadoraApp.sln      (Solução)
```

---

# ▶️ Como Rodar o Projeto

### 1️⃣ Clonar o repositório

```bash
git clone https://github.com/JJunior80/Testes-Unitarios-Calculadora.git
cd Testes-Unitarios-Calculadora
```

### 2️⃣ Restaurar dependências

```bash
dotnet restore
```

### 3️⃣ Rodar os Testes

Para executar a suíte de testes e ver os resultados no console:

```bash
dotnet test
```
---
![RESULTADO TEST](./assest/result-test.jpg)
---
### 4️⃣ Verificar Cobertura (Opcional)

Se tiver o Coverlet instalado:

```bash
dotnet test /p:CollectCoverage=true
```

---

# 🔌 Funcionalidades Implementadas

## 🔹 Operações Básicas

*   **Somar:** `Somar(int, int)`
*   **Subtrair:** `Subtrair(int, int)`
*   **Multiplicar:** `Multiplicar(int, int)`
*   **Dividir:** `Dividir(int, int)`

## 🔹 Regras de Negócio

*   **Validação de Divisão:** Lança `DivideByZeroException` se o divisor for 0.
*   **Histórico:** Mantém apenas as **3 últimas operações** realizadas.
*   **Formatação:** O histórico retorna "Res: [resultado] - data: [data]".

---

# 🧪 Executando os Testes

Este projeto utiliza **testes unitários isolados**, validando cada método da classe `CalculadoraImp`.

### Cenários Cobertos:

1.  **Soma:** Validação com múltiplos valores (`InlineData`).
2.  **Subtração:** Validação de positivos, negativos e zeros.
3.  **Multiplicação:** Teste de integridade aritmética.
4.  **Divisão:**
    *   Cenário Sucesso: Divisão exata.
    *   Cenário Falha: Tentativa de divisão por zero (validação de Exception).
5.  **Histórico:**
    *   Verificação de limite (máximo 3 itens).
    *   Verificação de não-nulo (`Assert.NotEmpty`).

---

# ⚠️ Dificuldades Encontradas e Como Resolver

Essa parte é a mais importante para quem estiver fazendo o módulo.

---

## ❌ 1. Erro "dotnet: command not found" no Git Bash

Problema:

Ao tentar rodar `dotnet new sln`, o terminal não reconhecia o comando.

Causa:

*   O SDK do .NET não estava nas variáveis de ambiente (PATH) do Windows.
*   Ou o Git Bash não estava enxergando o caminho de instalação.

Solução aplicada:

*   Verificar instalação via CMD (`dotnet --version`).
*   Adicionar `C:\Program Files\dotnet\` às Variáveis de Ambiente do Sistema.
*   Reiniciar o terminal.

---

## ❌ 2. Referência Circular ou Não Encontrada

Erro:

```text
The type or namespace name 'Calculadora' could not be found
```

Causa:

*   O projeto de testes não tinha referência ao projeto principal.

Solução aplicada:

Comando para vincular os projetos:

```bash
cd Calculadora.Tests
dotnet add reference ../Calculadora/Calculadora.csproj
```

---

## ❌ 3. Teste de Exceção (Divisão por Zero)

Dificuldade:

Como testar se o código *falha* corretamente?

Solução Prática com xUnit:

Uso de `Assert.Throws<T>` com uma *Action* (função anônima):

```csharp
Assert.Throws<DivideByZeroException>(
    () => _calc.Dividir(3, 0)
);
```

Isso garante que o sistema está blindado contra esse erro crítico.

---

# 🏗️ Arquitetura Aplicada

### 📂 Services (CalculadoraImp)

Contém toda a regra de negócio. É a classe "Pura", sem dependências externas complexas, facilitando o teste.

### 📂 Tests (CalculadoraTests)

Contém a suíte de validação. Usa o padrão **Arrange-Act-Assert**:
1.  **Arrange:** Prepara a calculadora.
2.  **Act:** Executa a operação.
3.  **Assert:** Valida o resultado.

---

# 🎯 Melhorias Futuras

*   [ ] Adicionar testes para números decimais (`double`/`decimal`)
*   [ ] Implementar CI/CD com GitHub Actions para rodar testes no Push
*   [ ] Criar uma interface gráfica ou API para consumir a calculadora
*   [ ] Aumentar a cobertura para cenários de estouro de memória (Overflow)

---

# 💡 Principais Aprendizados

*   Como configurar uma Solution (.sln) do zero no terminal
*   Diferença entre `[Fact]` (teste único) e `[Theory]` (teste com dados variados)
*   Importância de testar exceções, não apenas o "caminho feliz"
*   Como o TDD guia o design do código (o teste "pediu" o método de histórico)
*   Refatoração de código repetitivo usando métodos auxiliares (`AdicionarAoHistorico`)

---

# 👨‍💻 Autor

Desenvolvido por **Dev Júnior**
Em transição de infraestrutura para desenvolvimento backend e QA.

GitHub:
[https://github.com/JJunior80](https://github.com/JJunior80)

LinkedIn:
[https://www.linkedin.com/in/j-júnior-78b80a36](https://www.linkedin.com/in/j-júnior-78b80a36)
