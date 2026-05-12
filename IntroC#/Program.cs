/* 
 * Formas de crear un objeto en C# 
 * A la izquierda del = se declara la variablle
 * A la derecha del = se crea el objeto, indicando de que clase pertenece, y se le asigna a la variable
 */
Sale object0 = new Sale (15);
var object1 = new Sale(12);
Sale object2 = new(11);

var message = object0.GetInfo();
Console.WriteLine (message);


/*
 * Clases en C#
 */
class Sale
{
    /*
     * Aqui se indica la propiedad de la clase
     * Las propiedades son como variables, pero con un get y set, que permiten acceder a ellas desde fuera de la clase
     * El get permite obtener el valor de la propiedad
     * El set permite asignar un valor a la propiedad
     * Pueden ser publicas o privadas
     * Publicas: pueden ser accedidas desde fuera de la clase
     * Privadas: solo pueden ser accedidas desde dentro de la clase
     * Protectedas: pueden ser accedidas desde dentro de la clase, y desde las clases que heredan de esta clase
     */
    public decimal Total { get; set; }
    private decimal _total;
    protected decimal __total;

    /*
     * Constructores en C#
     * El constructor es un metodo especial que se ejecuta cuando se crea un objeto de la clase
     * Este sirve para inicializar las propiedades de la clase, o para realizar cualquier otra tarea que se necesite al crear un objeto
     */
    public Sale(decimal total)
    {
        this.Total = total;
    }

    /*
     * Metodos en C#
     * Un metodo es una funcion que pertenece a una clase, y que puede ser llamada desde fuera de la clase para realizar una tarea
     * Los metodos tambien pueden ser privados/publicos/protegidos
     */

    public string GetInfo()
    {
        return "El total es : " + this.Total;
    }
}