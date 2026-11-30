// NT 2026.005 v1.00, tipos de item e total da NF-e/NFC-e (PL 010h).
namespace NFe.Classes.Informacoes.Detalhe.Tributacao.Compartilhado
{
    public class gTribSN
    {
        public gIBSSN gIBSSN { get; set; }
        public gCBSSN gCBSSN { get; set; }
    }

    public class gIBSSN
    {
        private decimal aliquota;
        private decimal valor;

        public decimal pIBSSN
        {
            get => aliquota.Arredondar(4);
            set => aliquota = value;
        }

        public decimal vIBSSN
        {
            get => valor.Arredondar(2);
            set => valor = value;
        }
    }

    public class gCBSSN
    {
        private decimal aliquota;
        private decimal valor;

        public decimal pCBSSN
        {
            get => aliquota.Arredondar(4);
            set => aliquota = value;
        }

        public decimal vCBSSN
        {
            get => valor.Arredondar(2);
            set => valor = value;
        }
    }
}

namespace NFe.Classes.Informacoes.Total.IbsCbs
{
    public class gTribSNTotal
    {
        private decimal ibs;
        private decimal cbs;

        public decimal vIBSSN
        {
            get => ibs.Arredondar(2);
            set => ibs = value;
        }

        public decimal vCBSSN
        {
            get => cbs.Arredondar(2);
            set => cbs = value;
        }
    }
}
