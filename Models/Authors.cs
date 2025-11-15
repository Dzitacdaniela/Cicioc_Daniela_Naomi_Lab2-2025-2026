using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cicioc_Daniela_Naomi_Lab2.Models
{
    public class Authors
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}

public class AuthorsViewModel
{
    public int AuthorsId { get; set; }  // autorul selectat
    public List<SelectListItem> Authors { get; set; } // lista de opțiuni
}

