using DisposEx_20260410;

var foo = new Foo();

//foo.SuspendEvents();

//try
//{
//    Console.WriteLine("Main1");
//}
//finally
//{
//    foo.ResumeEvents();
//}

using (foo.SuspendEvents())
{
    Console.WriteLine("Main Version 2");
}
