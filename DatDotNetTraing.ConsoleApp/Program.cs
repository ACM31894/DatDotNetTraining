
            Console.WriteLine("Hello, World!");
            try
            {
               HttpClient httpClient = new HttpClient();// Api ထဲက get method ကို ခေါ်မယ်
               HttpResponseMessage response= await httpClient.GetAsync("https://localhost:7042/api/Product");
                if(response.IsSuccessStatusCode)
                {
                    string jsonResponse = await response.Content.ReadAsStringAsync();// response ကနေ data တွေကို string အနေနဲ့ ဖတ်မယ်
                    Console.WriteLine(jsonResponse);
                }
                else
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            Console.ReadLine();
       
