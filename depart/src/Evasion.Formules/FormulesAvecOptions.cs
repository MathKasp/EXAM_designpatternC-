namespace Evasion.Formules;

// Une classe par combinaison d'options, par héritage. Chaque nouvelle option double le nombre de
// classes, et les calculs sont recopiés d'une classe à l'autre. À REFACTORER (partie D).

// + 4 % du séjour, arrondi au centime
public class FormuleAvecAssurance : SejourSimple
{
    public FormuleAvecAssurance(string destination, int nuits, int voyageurs, decimal prixParNuit)
        : base(destination, nuits, voyageurs, prixParNuit) { }

    public override string Description => base.Description + " + assurance";
    public override decimal Prix() => Math.Round(base.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero);
}

// + 40 € par voyageur
public class FormuleAvecTransfert : SejourSimple
{
    public FormuleAvecTransfert(string destination, int nuits, int voyageurs, decimal prixParNuit)
        : base(destination, nuits, voyageurs, prixParNuit) { }

    public override string Description => base.Description + " + transfert aéroport";
    public override decimal Prix() => base.Prix() + 40m * Voyageurs;
}

// L'assurance, puis le transfert : les deux calculs ci-dessus, recopiés
public class FormuleAvecAssuranceEtTransfert : SejourSimple
{
    public FormuleAvecAssuranceEtTransfert(string destination, int nuits, int voyageurs, decimal prixParNuit)
        : base(destination, nuits, voyageurs, prixParNuit) { }

    public override string Description => base.Description + " + assurance + transfert aéroport";
    public override decimal Prix() => Math.Round(base.Prix() * 1.04m, 2, MidpointRounding.AwayFromZero) + 40m * Voyageurs;
}


public abstract class OptionFormule : IFormule
{
    protected readonly IFormule _formule;
    protected OptionFormule(IFormule formule) => _formule = formule;
    public int Nuits => _formule.Nuits;

    public abstract string Description { get; }
    public abstract decimal Prix();
}

public class Assurance : OptionFormule
{
    public Assurance(IFormule formule) : base(formule) {}
    public override string Description => _formule.Description + " + assurance";
    public override decimal Prix() => Math.Round(_formule.Prix() * 1.04m, 2 , MidpointRounding.AwayFromZero);

}

public class Transfert : OptionFormule
{
    public Transfert(IFormule formule) : base(formule) {}
    public override string Description => _formule.Description + " + transfert aéroport";
    public override decimal Prix() => _formule.Prix() + 40m * _formule.Voyageurs;
}

public class DemiPension : OptionFormule
{
    public DemiPension(IFormule formule) : base(formule) {}
    public override string Description => _formule.Description + " + demi-pension";
    public override decimal Prix() => _formule.Prix() + 20m * _formule.Voyageurs * _formule.Nuits;
}