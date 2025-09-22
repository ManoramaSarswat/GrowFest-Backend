// This is a workaround to prevent enum conflicts
#pragma warning disable CS0101 // The namespace 'OrganicLiving.Enums' already contains a definition

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
   // .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(s =>
    {
       // s.AddSingleton<IHttpResponderService, DefaultHttpResponderService>();
    //    s.AddAuthentication(options =>
    //    {
    //        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    //        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    //    }).AddJwtBearer(options =>
    //    {
    //        options.Authority = $"https://starblocks.us.auth0.com/";
    //        options.Audience = $"http://localhost:8100/api/master/customer/create";
    //    });
        s.AddLogging();
        s.AddDomainCollection();
        s.AddDALCollection();
        s.AddCosmosDocumentDb();
    })
    .Build();

host.Run();
