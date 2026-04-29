// See https://aka.ms/new-console-template for more information
using ChatSystem.CLI.Module;
using ChatSystem.Infrastructure.Core;
using ChatSystem.Infrastructure.Core.Contracts;
using ChatSystem.Infrastructure.Core.Providers;
using Ninject;

Console.WriteLine("Hello, World!");

//1. Register users new functionallity added
IKernel kernel = new StandardKernel(new ChatSystemModule());
var engine = kernel.Get<Engine>();
engine.Start();

