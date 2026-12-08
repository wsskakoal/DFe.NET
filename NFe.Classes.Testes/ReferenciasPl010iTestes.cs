using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFe.Classes.Informacoes.Detalhe;

namespace NFe.Classes.Testes;

[TestClass]
public class ReferenciasPl010iTestes
{
    [TestMethod]
    public void ReferenciasDePerdaEAntecipacaoFazemIdaEVoltaSemDescartarOrdemEIndicadores()
    {
        var item = new det
        {
            DFeReferenciado = new DFeReferenciado { chaveAcesso = "A", indRefPerda = 1 },
            gPagAntecipado = new List<ReferenciaAntecipacaoItem>
            {
                new() { refNFe = "X" }, new() { refNFe = "Y" }
            }
        };
        item.DocumentosReferenciados.Add(new DFeReferenciado { chaveAcesso = "B", nItem = 7, indRefPerda = 3 });
        var xml = SchemaTesteAuxiliar.Serializar(item);
        XNamespace n = SchemaTesteAuxiliar.NamespaceNFe;
        var raiz = XElement.Parse(xml);
        CollectionAssert.AreEqual(new[] { "DFeReferenciado", "DFeReferenciado", "gPagAntecipado" },
            raiz.Elements().Select(e => e.Name.LocalName).ToArray());
        var relido = SchemaTesteAuxiliar.Desserializar<det>(xml);
        Assert.AreEqual("A", relido.DFeReferenciado.chaveAcesso);
        Assert.AreEqual(3, relido.DocumentosReferenciados[1].indRefPerda);
        Assert.AreEqual(7, relido.DocumentosReferenciados[1].nItem);
        Assert.IsNull(raiz.Elements(n + "DFeReferenciado").First().Element(n + "nItem"));
        Assert.IsTrue(XNode.DeepEquals(raiz, XElement.Parse(SchemaTesteAuxiliar.Serializar(relido))));
        relido.DFeReferenciado = null;
        relido.gPagAntecipado.Clear();
        Assert.AreEqual(0, XElement.Parse(SchemaTesteAuxiliar.Serializar(relido)).Elements().Count());
    }
    [TestMethod]
    public void ObservacoesDoItemUsamNamespaceFiscalEAtributoXCampo()
    {
        var item = new det
        {
            obsItem = new()
            {
                obsCont = new() { xCampo = "PRECOCOMERCIAL", xTexto = "7.12345" },
                obsFisco = new() { xCampo = "FISCO", xTexto = "Texto" }
            }
        };
        XNamespace n = SchemaTesteAuxiliar.NamespaceNFe;
        var xml = XElement.Parse(SchemaTesteAuxiliar.Serializar(item));
        var observacoes = xml.Element(n + "obsItem")!;
        Assert.AreEqual("PRECOCOMERCIAL", observacoes.Element(n + "obsCont")!.Attribute("xCampo")!.Value);
        Assert.AreEqual("FISCO", observacoes.Element(n + "obsFisco")!.Attribute("xCampo")!.Value);
        Assert.AreEqual("7.12345", SchemaTesteAuxiliar.Desserializar<det>(xml.ToString()).obsItem.obsCont.xTexto);
    }
}
