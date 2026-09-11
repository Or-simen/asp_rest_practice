using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<MessageDb>(opt => opt.UseInMemoryDatabase("MessageList"));
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapGet("/messages", async (MessageDb db) => await db.Messages.ToListAsync());

app.MapGet(
    "/messages/{Messageid}",
    async (string Messageid, MessageDb db) =>
        await db.Messages.FindAsync(Messageid) is Message message
            ? Results.Ok(message)
            : Results.NotFound()
);

app.MapPost(
    "/messages",
    async (Message message, MessageDb db) =>
    {
        db.Messages.Add(message);
        await db.SaveChangesAsync();

        return Results.Created($"/messages/{message.Messageid}", message);
    }
);

app.MapPut(
    "/messages/{Messageid}",
    async (string Messageid, Message inputMessage, MessageDb db) =>
    {
        Message? message = await db.Messages.FindAsync(Messageid);

        if (message is null)
            return Results.NotFound();

        message.Content = inputMessage.Content;

        await db.SaveChangesAsync();

        return Results.Ok(message);
    }
);

app.MapDelete(
    "/messages/{Messageid}",
    async (string Messageid, MessageDb db) =>
    {
        if (await db.Messages.FindAsync(Messageid) is Message message)
        {
            db.Messages.Remove(message);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }
        return Results.NotFound();
    }
);

app.Run();
