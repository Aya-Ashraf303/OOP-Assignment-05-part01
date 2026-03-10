namespace OOP_Assignment_05_part01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            /*Q1 : What is an interface in C#?
             * Why do we use interfaces instead of depending on concrete classes directly?
             * Mention at least three benefits of using interface*/


            // An interface defines a contract that a class must follow. It specifies what a class can do, not how it does it
            // We use interfaces to make our code more flexible and loosely coupled
            //Enable polymorphism without inheritance
            //Remove tight coupling between classes
            //Enable multiple inheritance(behavior)
            #endregion

            #region Question02
            /*interface IEnglishSpeaker
            {
                void Greet();
            }
            interface IArabicSpeaker
            {
                void Greet();
            }
            class Translator : IEnglishSpeaker, IArabicSpeaker
            {
                public void Greet()
                {
                    Console.WriteLine("Hello / Ahlan");
                }
            }*/

            /*a) What is the problem with this design?
             * Both interfaces have a method called Greet() — how does the class handle it currently?*/
            // The problem with this design is : by implemnting this method in the class we enforce that Greet() method has the same logic in two difference interfaces 
            // and we now make it awned by the class not the interface

            /*b) How would you fix this so IEnglishSpeaker.Greet() says "Hello" and IArabicSpeaker.Greet() says "Ahlan"? What is this technique called?*/
            /* We can handle it by making Explicit Implementation by making two copies of this method each one has its own login and specify its interface name like
             * IEnglishSpeaker.Greet(){} . And now the implementation becomes specific to each interface we cannot access it through an abject of the class but through a reference of the interface
            */

            /*c) After applying your fix, can you call Greet() directly on a Translator object (e.g. translator.Greet())? Why or why not? How do you call each version?*/
            /* We can call Greet() by making an interface reference that refers to an translator object and then access the method 
             we cannot access it directly because it is not specific to the class but to the interface 
            Translator translator = new Translator();
            EX: IEnglishSpeaker  englishSpeaker = translator ;
            englishSpeaker.Greet() // Hello
            IArabicSpeaker arabicSpeaker = translator;
            arabicSpeaker.Greet() // Ahlan
             */
            #endregion

            #region Question03
            /*Q3 : Explain the difference between a shallow copy and a deep copy.
             * When would you use each one? What is the risk of using a shallow copy when the object has reference-type fields?*/
            // Shallow Copy : A shallow copy copies the object but copies references for reference-type fields
            // Deep Copy : A deep copy copies the object and all nested objects, creating fully independent duplicate
            /* Shallow → object is immutable, no nested reference state, performance is critical
             Deep → objects must be isolated, modifications should not affect original
             */
            #endregion

            #region Question04
            /*class Department { public string Name; }
                class Employee
                {
                    public string Title;
                    public Department Dept;
                    public Employee ShallowCopy() => (Employee)this.MemberwiseClone();
                }

                var e1 = new Employee { Title = "Dev", Dept = new Department { Name = "IT" } };
                var e2 = e1.ShallowCopy();
                e2.Title = "QA";
                e2.Dept.Name = "Testing";

                Console.WriteLine($"{e1.Title} - {e1.Dept.Name}"); --> Dev - Testing 
                Console.WriteLine($"{e2.Title} - {e2.Dept.Name}"); --> QA - Testing
            */

            
            #endregion
        }
    }
}
