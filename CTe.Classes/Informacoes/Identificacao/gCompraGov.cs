using CTe.Classes.Informacoes.Tipos;
using DFe.Classes;

namespace CTe.Classes.Informacoes.Identificacao
{
    public class gCompraGov
    {
        private decimal _pRedutor;

        public TipoEnteGov tpEnteGov { get; set; }

        public decimal pRedutor
        {
            get => _pRedutor.Arredondar(4);
            set => _pRedutor = value.Arredondar(4);
        }

        public string tpOperGov { get; set; }

        [System.Xml.Serialization.XmlElement("refDFeAnt")]
        public System.Collections.Generic.List<string> refDFeAnt { get; set; }

    }
}
