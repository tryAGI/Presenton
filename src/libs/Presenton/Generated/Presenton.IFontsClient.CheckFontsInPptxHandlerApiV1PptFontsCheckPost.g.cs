#nullable enable

namespace Presenton
{
    public partial interface IFontsClient
    {
        /// <summary>
        /// Check Fonts In Pptx Handler<br/>
        /// Extract fonts from a PPTX file and check their availability in Google Fonts.<br/>
        /// Returns:<br/>
        ///     FontCheckResponse with available and unavailable fonts
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Presenton.FontCheckResponse> CheckFontsInPptxHandlerApiV1PptFontsCheckPostAsync(

            global::Presenton.BodyCheckFontsInPptxHandlerApiV1PptFontsCheckPost request,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check Fonts In Pptx Handler<br/>
        /// Extract fonts from a PPTX file and check their availability in Google Fonts.<br/>
        /// Returns:<br/>
        ///     FontCheckResponse with available and unavailable fonts
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Presenton.AutoSDKHttpResponse<global::Presenton.FontCheckResponse>> CheckFontsInPptxHandlerApiV1PptFontsCheckPostAsResponseAsync(

            global::Presenton.BodyCheckFontsInPptxHandlerApiV1PptFontsCheckPost request,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check Fonts In Pptx Handler<br/>
        /// Extract fonts from a PPTX file and check their availability in Google Fonts.<br/>
        /// Returns:<br/>
        ///     FontCheckResponse with available and unavailable fonts
        /// </summary>
        /// <param name="pptxFile"></param>
        /// <param name="pptxFilename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Presenton.FontCheckResponse> CheckFontsInPptxHandlerApiV1PptFontsCheckPostAsync(
            byte[] pptxFile,
            string pptxFilename,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check Fonts In Pptx Handler<br/>
        /// Extract fonts from a PPTX file and check their availability in Google Fonts.<br/>
        /// Returns:<br/>
        ///     FontCheckResponse with available and unavailable fonts
        /// </summary>
        /// <param name="pptxFile">
        /// The stream to send as the multipart 'pptx_file' file part.
        /// </param>
        /// <param name="pptxFilename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Presenton.FontCheckResponse> CheckFontsInPptxHandlerApiV1PptFontsCheckPostAsync(
            global::System.IO.Stream pptxFile,
            string pptxFilename,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check Fonts In Pptx Handler<br/>
        /// Extract fonts from a PPTX file and check their availability in Google Fonts.<br/>
        /// Returns:<br/>
        ///     FontCheckResponse with available and unavailable fonts
        /// </summary>
        /// <param name="pptxFile">
        /// The stream to send as the multipart 'pptx_file' file part.
        /// </param>
        /// <param name="pptxFilename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Presenton.AutoSDKHttpResponse<global::Presenton.FontCheckResponse>> CheckFontsInPptxHandlerApiV1PptFontsCheckPostAsResponseAsync(
            global::System.IO.Stream pptxFile,
            string pptxFilename,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Check Fonts In Pptx Handler<br/>
        /// Extract fonts from a PPTX file and check their availability in Google Fonts.<br/>
        /// Returns:<br/>
        ///     FontCheckResponse with available and unavailable fonts
        /// </summary>
        /// <param name="pptxFile">
        /// The memory to send as the multipart 'pptx_file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="pptxFilename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Presenton.FontCheckResponse> CheckFontsInPptxHandlerApiV1PptFontsCheckPostAsync(
            global::System.ReadOnlyMemory<byte> pptxFile,
            string pptxFilename,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Check Fonts In Pptx Handler<br/>
        /// Extract fonts from a PPTX file and check their availability in Google Fonts.<br/>
        /// Returns:<br/>
        ///     FontCheckResponse with available and unavailable fonts
        /// </summary>
        /// <param name="pptxFile">
        /// The sequence to send as the multipart 'pptx_file' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="pptxFilename"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Presenton.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Presenton.FontCheckResponse> CheckFontsInPptxHandlerApiV1PptFontsCheckPostAsync(
            global::System.Buffers.ReadOnlySequence<byte> pptxFile,
            string pptxFilename,
            global::Presenton.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}