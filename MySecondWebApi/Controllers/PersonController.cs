using System.Xml.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using MySecondWebApi.Models;

namespace MySecondWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase
{
    //maintain a file Person.dat to add retriev in binary
    [HttpPut("binary")]
    public ActionResult Binary()
    {
        var samplePerson = new Person { UserName = "Alice", UserAge = 32 };

        //Binary Serialization
        using (var fs = new FileStream("person.dat", FileMode.Create))
        using (var writer = new BinaryWriter(fs))
        {
            writer.Write(samplePerson.UserName);
            writer.Write(samplePerson.UserAge);
        }
        Console.WriteLine("Binary serialization complete.");

        Person deserializedPerson;
        using (var fs = new FileStream("person.dat", FileMode.Open))
        using (var reader = new BinaryReader(fs))
        {
            deserializedPerson = new Person
            {
                UserName = reader.ReadString(),
                UserAge = reader.ReadInt32()
            };
        }
        Console.WriteLine("Deserialized Binary and returned deserialized object");
        return Ok(deserializedPerson);
    }

    //take in xml data, deserialize it and create new person and log it
    [HttpPost("xml/")]
    public ActionResult Xml([FromBody] string data)
    {
        var serializer = new XmlSerializer(typeof(Person));
        Person deserializedPerson;

        using (var reader = new StringReader(data))
        {
            deserializedPerson = (Person)serializer.Deserialize(reader);
            Console.WriteLine("XML Deserialized and returned ");
        }
        return Ok(deserializedPerson);
    }
}