#nullable enable

namespace EigenAI
{
    public partial interface IEigenAIClient
    {
        /// <summary>
        /// Generate or edit an image.<br/>
        /// Generates images from text prompts with JSON requests, or edits images with multipart form uploads depending on the selected model.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::EigenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> GenerateImageAsBytesAsync(

            global::EigenAI.ImageGenerationRequest request,
            global::EigenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate or edit an image.<br/>
        /// Generates images from text prompts with JSON requests, or edits images with multipart form uploads depending on the selected model.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::EigenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> GenerateImageAsBytesAsStreamAsync(

            global::EigenAI.ImageGenerationRequest request,
            global::EigenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate or edit an image.<br/>
        /// Generates images from text prompts with JSON requests, or edits images with multipart form uploads depending on the selected model.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::EigenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::EigenAI.AutoSDKHttpResponse<global::System.IO.Stream>> GenerateImageAsBytesAsStreamAsResponseAsync(

            global::EigenAI.ImageGenerationRequest request,
            global::EigenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate or edit an image.<br/>
        /// Generates images from text prompts with JSON requests, or edits images with multipart form uploads depending on the selected model.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::EigenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> GenerateImageAsBytesWriteToAsync(

            global::EigenAI.ImageGenerationRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::EigenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate or edit an image.<br/>
        /// Generates images from text prompts with JSON requests, or edits images with multipart form uploads depending on the selected model.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::EigenAI.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::EigenAI.AutoSDKHttpResponse<byte[]>> GenerateImageAsBytesAsResponseAsync(

            global::EigenAI.ImageGenerationRequest request,
            global::EigenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Generate or edit an image.<br/>
        /// Generates images from text prompts with JSON requests, or edits images with multipart form uploads depending on the selected model.
        /// </summary>
        /// <param name="model">
        /// Model ID selected from the EigenAI model library.
        /// </param>
        /// <param name="prompt">
        /// Text prompt describing what to generate.
        /// </param>
        /// <param name="seed"></param>
        /// <param name="mode"></param>
        /// <param name="realTime"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <param name="guidanceScale"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<byte[]> GenerateImageAsBytesAsync(
            string model,
            string prompt,
            int? seed = default,
            global::EigenAI.ImageGenerationRequestMode? mode = default,
            bool? realTime = default,
            int? width = default,
            int? height = default,
            double? guidanceScale = default,
            global::EigenAI.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}