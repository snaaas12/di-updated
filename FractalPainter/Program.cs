using FractalPainting.Application;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

<<<<<<< HEAD
//services.AddSingleton<IApiAction, KochFractalAction>();
//services.AddSingleton<IApiAction, >();

//var serviceProvider = services.BuildServiceProvider();
//var app = serviceProvider.GetRequiredService < App();
=======
// services.AddSingleton<IApiAction, KochFractalAction>();
// services.AddSingleton<IApiAction, >();
//
// var serviceProvider = services.BuildServiceProvider();
// var app = serviceProvider.GetRequiredService<App();
>>>>>>> upstream/master

await new App().Run();