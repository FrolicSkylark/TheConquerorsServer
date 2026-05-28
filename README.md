# Compile Proto
protoc --csharp_out=TheConquerors.Shared/Network --proto_path=TheConquerors.Shared/Network Define.proto Message.proto

# Compile Project
dotnet build
dotnet run --project TheConquerors.Server