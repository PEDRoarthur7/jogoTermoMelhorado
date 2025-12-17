using Microsoft.VisualStudio.TestTools.UnitTesting;
using TermoLib;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace TermoTest
{
    [TestClass]
    public sealed class TestTermo
    {
        [TestMethod]
        public async Task TestCarregarPalavrasOnline()
        {
            // Arrange (Organização)
            // URL atualizada para o link direto (master ao invés de refs/heads/master)
            string url = "https://raw.githubusercontent.com/Casdak7/palavras/master/palavras.txt";

            // Act (Ação)
            // AGORA usamos o método estático de fábrica
            Termo termo = await Termo.CriarJogoOnlineAsync(url);

            // Assert (Verificação)
            // 1. Verifica se a lista de palavras não está vazia.
            Assert.IsTrue(termo.palavras.Count > 0, "A lista de palavras carregada da internet não deveria estar vazia.");

            // 2. Verifica se TODAS as palavras na lista têm 5 letras.
            Assert.IsTrue(termo.palavras.All(p => p.Length == 5), "Nem todas as palavras carregadas têm 5 letras.");

            // 3. Verifica se uma palavra válida foi sorteada
            Assert.IsFalse(string.IsNullOrEmpty(termo.palavraSorteada), "A palavra sorteada não pode ser nula ou vazia.");
            Assert.AreEqual(5, termo.palavraSorteada.Length, "A palavra sorteada deve ter 5 letras.");
            Assert.AreNotEqual("ERRO!", termo.palavraSorteada, "O sorteio não pode resultar em 'ERRO!'.");


            // 4. Imprime uma confirmação no console.
            Console.WriteLine($"✅ Sucesso! Carregadas {termo.palavras.Count} palavras de 5 letras da URL.");
            Console.WriteLine("Palavra sorteada: " + termo.palavraSorteada);
        }

        [TestMethod]
        public void TestJogo()
        {
            // Arrange
            // Agora usamos a fábrica local
            Termo termo = Termo.CriarJogoLocal();

            // Forçar uma palavra conhecida para tornar o teste previsível
            termo.palavraSorteada = "TIGRE";

            // (O resto do seu TestJogo e outros testes continuam aqui...)
            // termo.ChecaPalavra("TESTE");
            // ...
        }
    }
}