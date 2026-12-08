using System.Xml.Serialization;

namespace NFe.Classes.Informacoes.Detalhe.Observacao
{
    [XmlType(AnonymousType = true)]
    public class obsFisco
    {
        /// <summary>
        ///     VA06 - Identificação do campo
        /// </summary>
        [XmlAttribute]
        public string xCampo { get; set; }

        /// <summary>
        ///     VA07 - Conteúdo do campo
        /// </summary>
        public string xTexto { get; set; }
    }
}
