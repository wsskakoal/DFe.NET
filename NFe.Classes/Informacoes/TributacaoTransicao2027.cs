// Grupos e campos do pacote oficial PL 010h v1.03, NT 2025.002, 2026.006 e 2026.008.
using System.Xml.Serialization;
using NFe.Classes.Informacoes.Detalhe.Tributacao.Estadual.Tipos;

namespace NFe.Classes.Informacoes.Pagamento
{
    public class gPgtoVincItem
    {
        [XmlAttribute] public string nPag { get; set; }
        [XmlAttribute] public string idTransacao { get; set; }

        public string tpMeioPgto { get; set; }
        public string CNPJReceb { get; set; }
        public string CNPJBasePSP { get; set; }
    }
}

namespace NFe.Classes.Informacoes.Detalhe.Tributacao.Estadual
{
    public class ICMSPrevistoPagtoAntecip : ICMSBasico
    {
        private decimal valor;
        public decimal vICMSPrevisto
        {
            get => valor.Arredondar(2);
            set => valor = value;
        }
    }
}

namespace NFe.Classes.Informacoes.Detalhe.Tributacao.Compartilhado.InformacoesIbsCbs
{
    public class gIBSMonoAdValorem
    {
        public gMonoPadraoIBSAdValorem gMonoPadrao { get; set; }
        public gMonoRetenIBSAdValorem gMonoReten { get; set; }
        public gMonoRetIBS gMonoRet { get; set; }
        public gpBioDiferencaIBS gpBioDiferenca { get; set; }
    }

    public class gMonoPadraoIBSAdRem
    {
        private decimal _qBCMono;
        private decimal _adRemIBS;
        private decimal _vIBSMono;

        public decimal qBCMono
        {
            get => _qBCMono.Arredondar(4);
            set => _qBCMono = value;
        }

        public decimal adRemIBS
        {
            get => _adRemIBS.Arredondar(4);
            set => _adRemIBS = value;
        }

        public decimal vIBSMono
        {
            get => _vIBSMono.Arredondar(2);
            set => _vIBSMono = value;
        }
    }

    public class gMonoRetenIBSAdRem
    {
        private decimal _qBCMonoReten;
        private decimal _adRemIBSReten;
        private decimal _vIBSMonoReten;

        public decimal qBCMonoReten
        {
            get => _qBCMonoReten.Arredondar(4);
            set => _qBCMonoReten = value;
        }

        public decimal adRemIBSReten
        {
            get => _adRemIBSReten.Arredondar(4);
            set => _adRemIBSReten = value;
        }

        public decimal vIBSMonoReten
        {
            get => _vIBSMonoReten.Arredondar(2);
            set => _vIBSMonoReten = value;
        }
    }

    public class gMonoPadraoIBSAdValorem
    {
        private decimal _vBCMono;
        private decimal _pAliqMonoUF;
        private decimal _vIBSMonoUF;
        private decimal _pAliqMonoMun;
        private decimal _vIBSMonoMun;
        private decimal _vIBSMono;

        public decimal vBCMono
        {
            get => _vBCMono.Arredondar(2);
            set => _vBCMono = value;
        }

        public decimal pAliqMonoUF
        {
            get => _pAliqMonoUF.Arredondar(4);
            set => _pAliqMonoUF = value;
        }

        public decimal vIBSMonoUF
        {
            get => _vIBSMonoUF.Arredondar(2);
            set => _vIBSMonoUF = value;
        }

        public decimal pAliqMonoMun
        {
            get => _pAliqMonoMun.Arredondar(4);
            set => _pAliqMonoMun = value;
        }

        public decimal vIBSMonoMun
        {
            get => _vIBSMonoMun.Arredondar(2);
            set => _vIBSMonoMun = value;
        }

        public decimal vIBSMono
        {
            get => _vIBSMono.Arredondar(2);
            set => _vIBSMono = value;
        }
    }

    public class gMonoRetenIBSAdValorem
    {
        private decimal _vBCMonoReten;
        private decimal _pAliqMonoReten;
        private decimal _vIBSMonoReten;

        public decimal vBCMonoReten
        {
            get => _vBCMonoReten.Arredondar(2);
            set => _vBCMonoReten = value;
        }

        public decimal pAliqMonoReten
        {
            get => _pAliqMonoReten.Arredondar(4);
            set => _pAliqMonoReten = value;
        }

        public decimal vIBSMonoReten
        {
            get => _vIBSMonoReten.Arredondar(2);
            set => _vIBSMonoReten = value;
        }
    }

    public class gpBioDiferencaIBS
    {
        private decimal _qBCBioComb;
        private decimal _vIBSDiferenca;

        public decimal qBCBioComb
        {
            get => _qBCBioComb.Arredondar(4);
            set => _qBCBioComb = value;
        }

        public decimal vIBSDiferenca
        {
            get => _vIBSDiferenca.Arredondar(2);
            set => _vIBSDiferenca = value;
        }
    }

    public class gCBSMonoAdValorem
    {
        public gMonoPadraoCBSAdValorem gMonoPadrao { get; set; }
        public gMonoRetenCBSAdValorem gMonoReten { get; set; }
        public gMonoRetCBS gMonoRet { get; set; }
        public gpBioDiferencaCBS gpBioDiferenca { get; set; }
    }

    public class gMonoPadraoCBSAdRem
    {
        private decimal _qBCMono;
        private decimal _adRemCBS;
        private decimal _vCBSMono;

        public decimal qBCMono
        {
            get => _qBCMono.Arredondar(4);
            set => _qBCMono = value;
        }

        public decimal adRemCBS
        {
            get => _adRemCBS.Arredondar(4);
            set => _adRemCBS = value;
        }

        public decimal vCBSMono
        {
            get => _vCBSMono.Arredondar(2);
            set => _vCBSMono = value;
        }
    }

    public class gMonoRetenCBSAdRem
    {
        private decimal _qBCMonoReten;
        private decimal _adRemCBSReten;
        private decimal _vCBSMonoReten;

        public decimal qBCMonoReten
        {
            get => _qBCMonoReten.Arredondar(4);
            set => _qBCMonoReten = value;
        }

        public decimal adRemCBSReten
        {
            get => _adRemCBSReten.Arredondar(4);
            set => _adRemCBSReten = value;
        }

        public decimal vCBSMonoReten
        {
            get => _vCBSMonoReten.Arredondar(2);
            set => _vCBSMonoReten = value;
        }
    }

    public class gMonoPadraoCBSAdValorem
    {
        private decimal _vBCMono;
        private decimal _pAliqMonoCBS;
        private decimal _vCBSMono;

        public decimal vBCMono
        {
            get => _vBCMono.Arredondar(2);
            set => _vBCMono = value;
        }

        public decimal pAliqMonoCBS
        {
            get => _pAliqMonoCBS.Arredondar(4);
            set => _pAliqMonoCBS = value;
        }

        public decimal vCBSMono
        {
            get => _vCBSMono.Arredondar(2);
            set => _vCBSMono = value;
        }
    }

    public class gMonoRetenCBSAdValorem
    {
        private decimal _vBCMonoReten;
        private decimal _pAliqMonoReten;
        private decimal _vCBSMonoReten;

        public decimal vBCMonoReten
        {
            get => _vBCMonoReten.Arredondar(2);
            set => _vBCMonoReten = value;
        }

        public decimal pAliqMonoReten
        {
            get => _pAliqMonoReten.Arredondar(4);
            set => _pAliqMonoReten = value;
        }

        public decimal vCBSMonoReten
        {
            get => _vCBSMonoReten.Arredondar(2);
            set => _vCBSMonoReten = value;
        }
    }

    public class gpBioDiferencaCBS
    {
        private decimal _qBCBioComb;
        private decimal _vCBSDiferenca;

        public decimal qBCBioComb
        {
            get => _qBCBioComb.Arredondar(4);
            set => _qBCBioComb = value;
        }

        public decimal vCBSDiferenca
        {
            get => _vCBSDiferenca.Arredondar(2);
            set => _vCBSDiferenca = value;
        }
    }
}
