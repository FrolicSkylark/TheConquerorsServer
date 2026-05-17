# Compile Proto
protoc --csharp_out=TheConquerors.Shared --proto_path=TheConquerors.Shared Define.proto Message.proto

# Compile Project
dotnet build
dotnet run --project TheConquerors.Server