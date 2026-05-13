const { defineConfig } = require('@vue/cli-service')
const path = require('path')

module.exports = defineConfig({
  transpileDependencies: true,
  parallel: false,
  devServer: {
    open: true,
    port: 8080,
    client: {
      overlay: {
        errors: false,
        warnings: false,
        runtimeErrors: false
      }
    },
    proxy: {
      '/api': {
        target: 'http://localhost:5103',
        changeOrigin: true,
        pathRewrite: {
          '^/api': '/api'
        }
      },
      '/sensorhub': {
        target: 'http://localhost:5103',
        changeOrigin: true,
        ws: true
      }
    }
  },
  lintOnSave: false,
  configureWebpack: {
    resolve: {
      alias: {
        '@': path.resolve(__dirname, 'src')
      }
    }
  }
})
