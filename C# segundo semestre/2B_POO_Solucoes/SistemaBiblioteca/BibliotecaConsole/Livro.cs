public class Livro
{
    //
    // propriedades
    //;
    public string autor, titulo;
    public int paginas, codigo;
    public double preco;





    //
    // métodos 
    //

    public Livro(int codigo, string tit, string aut, int pag, double prc)
    {
        this.codigo = codigo;
        this.titulo = tit;
        this.autor = aut;
        this.paginas = pag;
        this.preco = prc;
    }

    public void ImprimirLivro()
    {
        Console.WriteLine($"---- Dados do Livro {this.codigo} ---- ");
        Console.WriteLine($"Codigo         : {this.codigo}");
        Console.WriteLine($"Titulo         : {this.titulo}");
        Console.WriteLine($"Autor          : {this.autor}");
        Console.WriteLine($"Num de paginas : {this.paginas}");
        Console.WriteLine($"Preco          : {this.preco}");
        Console.WriteLine("");

    }



}