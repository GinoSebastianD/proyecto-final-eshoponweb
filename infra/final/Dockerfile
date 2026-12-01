FROM mcr.microsoft.com/dotnet/aspnet:10.0
ARG APP
WORKDIR /app
COPY .final/publish/${APP}/ ./
RUN mkdir -p /data && chown -R app:app /app /data
USER app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
