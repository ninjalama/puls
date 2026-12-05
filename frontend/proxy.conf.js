module.exports = {
    "/api": {
        target: process.env["services__bff__https__0"] || process.env["services__bff__http__0"],
        secure: false,
        changeOrigin: true
    }
}
