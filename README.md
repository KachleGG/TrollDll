# TrollDll
A class library written in C# for running troll dll files from your programs.

## Configouration/Editation

For editing the Part from which you run the actuall classes (eg.: The "Application" part in: `Application.Manager.Run()`), you need to edit the namespace of the project.

For editing the Class (eg.: The "Manager" part in: `Application.Manager.Run()`), you need to edit the class name.

For the method it should be obvious just rename the method.

For switching the sound and image you need to make sure they have their Build Action set to Embedded resource.

## Compilation

You can compile by building or publishing and copying the single file named `{namespace}.dll`. That is all

## Deployment

In your project just click Add -> Add project reference -> Browse and select your dll file.
