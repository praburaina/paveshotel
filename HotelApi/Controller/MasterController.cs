using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("api/[Controller]")]
public class MasterController: ControllerBase
{
    
   [HttpGet]
   public async Task<IActionResult> GetHotels()
{  

    List<GetHotels> data = new  List<GetHotels>()
    {
        new GetHotels { HotelName="pavi",id=1},
        new GetHotels { HotelName="prabu",id=2},
        new GetHotels { HotelName="afrun",id=3},
        new GetHotels { HotelName="karthi",id=4},
    };
        
        return Ok(data);
}

}



public class GetHotels{
    public string? HotelName {get;set;}
    public int id {get;set;}
   
}