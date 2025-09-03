using ClassIntro3;

airPlane airPlane = new airPlane();
airPlane.Name = "B-2";
airPlane.price = 2.500000;
airPlane.color = "black";
airPlane.year = new DateOnly(1999, 5, 6);

Console.WriteLine(airPlane.color);
Console.WriteLine(airPlane.Name);
Console.WriteLine(airPlane.price);
Console.WriteLine(airPlane.year);