window.addEventListener('DOMContentLoaded', () => {
    SwaggerUIBundle({
        url: './v1/swagger.json',
        dom_id: '#swagger-ui',
        docExpansion: 'none',
        validatorUrl: null
    });
});
