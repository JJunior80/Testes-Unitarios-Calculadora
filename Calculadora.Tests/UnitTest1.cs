using System; // Importa funcionalidades do sistema
using Xunit; // Importa o framework de testes xUnit
using global::Calculadora.Services; // Importa o projeto da Calculadora para ser testado

namespace Calculadora.Tests // Namespace do projeto de testes
{
    // Classe pública que contém os testes
    public class CalculadoraTests
    {
        // Instância da calculadora que será usada em todos os testes
        private CalculadoraImp _calc;

        // Construtor dos testes: Prepara o cenário (Setup)
        public CalculadoraTests()
        {
            // Instancia a calculadora passando uma data fixa para teste
            _calc = new CalculadoraImp("17/02/2026");
        }

        // [Theory] permite rodar o mesmo teste com vários conjuntos de dados (InlineData)
        // Cenário: Testar a função Somar com diferentes valores
        [Theory]
        [InlineData(1, 2, 3)] // 1 + 2 deve ser 3
        [InlineData(4, 5, 9)] // 4 + 5 deve ser 9
        public void TestarSomar(int val1, int val2, int resultadoEsperado)
        {
            // Act (Agir): Executa o método Somar da calculadora
            int resultadoCalculado = _calc.Somar(val1, val2);

            // Assert (Validar): Verifica se o resultado calculado é igual ao esperado
            Assert.Equal(resultadoEsperado, resultadoCalculado);
        }

        // Cenário: Testar a função Subtrair
        [Theory]
        [InlineData(6, 2, 4)] // 6 - 2 deve ser 4
        [InlineData(5, 5, 0)] // 5 - 5 deve ser 0
        public void TestarSubtrair(int val1, int val2, int resultadoEsperado)
        {
            // Act: Executa a subtração
            int resultadoCalculado = _calc.Subtrair(val1, val2);

            // Assert: Valida o resultado
            Assert.Equal(resultadoEsperado, resultadoCalculado);
        }

        // Cenário: Testar a função Multiplicar
        [Theory]
        [InlineData(1, 2, 2)] // 1 * 2 deve ser 2
        [InlineData(4, 5, 20)] // 4 * 5 deve ser 20
        public void TestarMultiplicar(int val1, int val2, int resultadoEsperado)
        {
            // Act: Executa a multiplicação
            int resultadoCalculado = _calc.Multiplicar(val1, val2);

            // Assert: Valida o resultado
            Assert.Equal(resultadoEsperado, resultadoCalculado);
        }

        // Cenário: Testar a função Dividir com divisões exatas
        [Theory]
        [InlineData(6, 2, 3)] // 6 / 2 deve ser 3
        [InlineData(5, 5, 1)] // 5 / 5 deve ser 1
        public void TestarDividir(int val1, int val2, int resultadoEsperado)
        {
            // Act: Executa a divisão
            int resultadoCalculado = _calc.Dividir(val1, val2);

            // Assert: Valida o resultado
            Assert.Equal(resultadoEsperado, resultadoCalculado);
        }

        // [Fact] é usado para testes que não variam os parâmetros de entrada
        // Cenário: Validar a regra de negócio que impede divisão por zero
        [Fact]
        public void TestarDivisaoPorZero()
        {
            // Arrange (Preparar): Define os valores
            // Act & Assert (Agir e Validar): 
            // Verifica se chamar Dividir(3, 0) lança a exceção "DivideByZeroException"
            Assert.Throws<DivideByZeroException>(
                () => _calc.Dividir(3, 0)
            );
        }

        // Cenário: Testar se o histórico guarda as operações e respeita o limite
        [Fact]
        public void TestarHistorico()
        {
            // Arrange: Realiza 4 operações para encher o histórico
            _calc.Somar(1, 2); // Historico: 1 item
            _calc.Somar(2, 8); // Historico: 2 itens
            _calc.Somar(3, 7); // Historico: 3 itens
            _calc.Somar(4, 1); // Historico: 4 itens (o primeiro deve sair)

            // Act: Pede a lista de histórico
            var lista = _calc.Historico();

            // Assert: Valida as regras
            Assert.NotEmpty(lista); // A lista não pode estar vazia
            Assert.Equal(3, lista.Count); // A lista deve ter EXATAMENTE 3 itens
        }
    }
}